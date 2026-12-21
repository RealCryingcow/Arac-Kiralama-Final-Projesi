using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Hubs;
using AracKiralamaAPI.Mapping;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralamaAPI.Controllers
{
    [Authorize]
    public class ReservationsController : BaseController
    {
        private static readonly ReservationStatus[] Blocking = { ReservationStatus.Beklemede, ReservationStatus.Onaylandi, ReservationStatus.Kirada };
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly UserRepository _userRepository;
        private readonly IHubContext<AdminHub> _hub;

        public ReservationsController(ReservationRepository reservationRepository, CarRepository carRepository, UserRepository userRepository, IHubContext<AdminHub> hub)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _userRepository = userRepository;
            _hub = hub;
        }

        [HttpPost("quote")]
        public async Task<IActionResult> Quote([FromBody] ReservationCreateDto dto)
        {
            var car = await _carRepository.GetByIdAsync(dto.CarId);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });

            var user = await _userRepository.GetByIdAsync(UserId!);
            return Ok(await _reservationRepository.QuoteAsync(car, dto, user));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReservationCreateDto dto)
        {
            var car = await _carRepository.GetByIdAsync(dto.CarId);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });

            var user = await _userRepository.GetByIdAsync(UserId!);
            if (user == null)
                return Unauthorized();

            var quote = await _reservationRepository.QuoteAsync(car, dto, user);
            if (!quote.Available)
                return Fail(quote.Message);

            var reservation = new Reservation
            {
                ReservationNo = await _reservationRepository.GenerateNoAsync(),
                CarId = car.Id,
                UserId = user.Id,
                PickupLocationId = dto.PickupLocationId,
                ReturnLocationId = dto.ReturnLocationId,
                PickupDate = dto.PickupDate,
                ReturnDate = dto.ReturnDate,
                TotalDays = quote.Days,
                ChildSeat = dto.ChildSeat,
                ExtraDriver = dto.ExtraDriver,
                FullInsurance = dto.FullInsurance,
                DailyPrice = car.DailyPrice,
                Discount = quote.Discount,
                ExtrasPrice = quote.Extras,
                DropOffFee = quote.DropOffFee,
                TotalPrice = quote.Total,
                Note = dto.Note
            };

            await _reservationRepository.AddAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            var saved = await _reservationRepository.GetByIdAsync(reservation.Id);
            await _hub.Notify("NewReservation", new { reservation = saved!.ToDto(), time = DateTime.Now.ToString("HH:mm") });

            return Done($"Rezervasyonunuz alındı. Rezervasyon no: {reservation.ReservationNo}", new { reservation.Id, reservation.ReservationNo });
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMine()
        {
            var list = await _reservationRepository.GetByUserAsync(UserId!);
            return Ok(list.Select(r => r.ToDto()));
        }

        [HttpGet("my/{id:int}")]
        public async Task<IActionResult> GetMineById(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null || reservation.UserId != UserId)
                return NotFound(new { message = "Rezervasyon bulunamadı." });
            return Ok(reservation.ToDto());
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null || reservation.UserId != UserId)
                return NotFound(new { message = "Rezervasyon bulunamadı." });
            if (!reservation.ToDto().CanCancel)
                return Fail("Bu rezervasyon iptal edilemez. Alış saatine 24 saatten az kalan rezervasyonlar için bizi arayın.");

            reservation.Status = ReservationStatus.IptalEdildi;
            _reservationRepository.Update(reservation);
            await _reservationRepository.SaveChangesAsync();
            await NotifyStatus(reservation, reservation.User?.FullName ?? "Müşteri");
            return Done($"{reservation.ReservationNo} numaralı rezervasyonunuz iptal edildi.");
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ReservationStatus? status, [FromQuery] string? search, [FromQuery] int take = 500)
        {
            var list = await _reservationRepository.GetFilteredAsync(status, search, take);
            return Ok(list.Select(r => r.ToDto()));
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return NotFound(new { message = "Rezervasyon bulunamadı." });
            return Ok(reservation.ToDto());
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet("today")]
        public async Task<IActionResult> GetToday()
        {
            return Ok(new
            {
                pickups = (await _reservationRepository.GetTodayAsync(true)).Select(r => r.ToDto()),
                returns = (await _reservationRepository.GetTodayAsync(false)).Select(r => r.ToDto())
            });
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ReservationStatusDto dto)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return NotFound(new { message = "Rezervasyon bulunamadı." });

            if (!Blocking.Contains(reservation.Status) && Blocking.Contains(dto.Status) &&
                !await _carRepository.IsAvailableAsync(reservation.CarId, reservation.PickupDate, reservation.ReturnDate, reservation.Id))
                return Fail("Araç bu tarihlerde başka bir rezervasyonla dolu, durum değiştirilemedi.");

            reservation.Status = dto.Status;
            if (dto.AdminNote != null)
                reservation.AdminNote = dto.AdminNote.Trim();
            _reservationRepository.Update(reservation);
            await _reservationRepository.SaveChangesAsync();
            await NotifyStatus(reservation, UserName);
            return Done($"{reservation.ReservationNo} durumu güncellendi.", new { status = reservation.Status.ToString() });
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return NotFound(new { message = "Rezervasyon bulunamadı." });

            _reservationRepository.Remove(reservation);
            await _reservationRepository.SaveChangesAsync();
            return Done($"{reservation.ReservationNo} silindi.");
        }

        private Task NotifyStatus(Reservation r, string by)
        {
            return _hub.Notify("ReservationStatusChanged", new
            {
                id = r.Id,
                no = r.ReservationNo,
                status = r.Status.ToString(),
                by,
                time = DateTime.Now.ToString("HH:mm")
            });
        }
    }
}
