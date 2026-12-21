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
    public class CarsController : BaseController
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".svg" };
        private readonly CarRepository _carRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly IHubContext<AdminHub> _hub;

        public CarsController(CarRepository carRepository, ReservationRepository reservationRepository, ReviewRepository reviewRepository,
            IWebHostEnvironment environment, IHubContext<AdminHub> hub)
        {
            _carRepository = carRepository;
            _reservationRepository = reservationRepository;
            _reviewRepository = reviewRepository;
            _environment = environment;
            _hub = hub;
        }

        [HttpGet]
        public async Task<IActionResult> GetCars([FromQuery] CarFilterDto filter)
        {
            var cars = await _carRepository.SearchAsync(filter);
            return Ok(cars.Select(c => c.ToListDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCar(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null || (!car.IsActive && !User.IsInRole(RoleNames.Admin)))
                return NotFound(new { message = "Araç bulunamadı." });

            var dto = car.ToDetailsDto();
            dto.SimilarCars = (await _carRepository.SearchAsync(new CarFilterDto { CategoryId = car.CategoryId }))
                .Where(c => c.Id != id).Take(3).Select(c => c.ToListDto()).ToList();

            if (UserId != null)
            {
                dto.AlreadyReviewed = await _reviewRepository.AnyAsync(r => r.CarId == id && r.UserId == UserId);
                dto.CanReview = !dto.AlreadyReviewed && await _reservationRepository.HasCompletedRentalAsync(UserId, id);
            }
            return Ok(dto);
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminCars([FromQuery] CarFilterDto filter)
        {
            filter.Sort ??= "year_desc";
            var cars = await _carRepository.SearchAsync(filter, includeInactive: true);
            return Ok(cars.OrderByDescending(c => c.Id).Select(c => c.ToListDto()));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpGet("admin/{id:int}")]
        public async Task<IActionResult> GetAdminCar(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });
            return Ok(car.ToDetailsDto());
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateCar([FromForm] CarSaveDto dto)
        {
            if (await _carRepository.PlateExistsAsync(dto.Plate))
                return Fail("Bu plaka ile kayıtlı başka bir araç var.");

            var car = new Car();
            dto.Apply(car);

            try
            {
                car.ImageUrl = await SaveImage(dto.Image) ?? "/img/car-gray.svg";
            }
            catch (InvalidOperationException ex)
            {
                return Fail(ex.Message);
            }

            await _carRepository.AddAsync(car);
            await _carRepository.SaveChangesAsync();
            await _hub.Notify("CarUpdated", new { id = car.Id, name = $"{car.Brand} {car.Model}", action = "eklendi" });
            return Done($"{car.Brand} {car.Model} eklendi.", new { car.Id });
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCar(int id, [FromForm] CarSaveDto dto)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });
            if (await _carRepository.PlateExistsAsync(dto.Plate, id))
                return Fail("Bu plaka ile kayıtlı başka bir araç var.");

            dto.Apply(car);
            if (dto.Image != null)
            {
                try
                {
                    var newUrl = await SaveImage(dto.Image);
                    DeleteImage(car.ImageUrl);
                    car.ImageUrl = newUrl;
                }
                catch (InvalidOperationException ex)
                {
                    return Fail(ex.Message);
                }
            }

            _carRepository.Update(car);
            await _carRepository.SaveChangesAsync();
            await _hub.Notify("CarUpdated", new { id = car.Id, name = $"{car.Brand} {car.Model}", action = "güncellendi" });
            return Done($"{car.Brand} {car.Model} güncellendi.");
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPatch("{id:int}/toggle-active")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });

            car.IsActive = !car.IsActive;
            _carRepository.Update(car);
            await _carRepository.SaveChangesAsync();
            await _hub.Notify("CarUpdated", new { id = car.Id, name = $"{car.Brand} {car.Model}", action = car.IsActive ? "yayına alındı" : "yayından kaldırıldı" });
            return Done(car.IsActive ? "Araç yayına alındı." : "Araç yayından kaldırıldı.", new { value = car.IsActive });
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPatch("{id:int}/toggle-featured")]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });

            car.IsFeatured = !car.IsFeatured;
            _carRepository.Update(car);
            await _carRepository.SaveChangesAsync();
            return Done(car.IsFeatured ? "Araç öne çıkarıldı." : "Araç öne çıkanlardan kaldırıldı.", new { value = car.IsFeatured });
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });

            if (await _carRepository.HasReservationsAsync(id))
            {
                car.IsActive = false;
                _carRepository.Update(car);
                await _carRepository.SaveChangesAsync();
                return Done("Aracın rezervasyon geçmişi olduğu için silinmedi, yayından kaldırıldı.");
            }

            DeleteImage(car.ImageUrl);
            _carRepository.Remove(car);
            await _carRepository.SaveChangesAsync();
            return Done("Araç silindi.");
        }

        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                throw new InvalidOperationException("Sadece JPG, PNG, WEBP veya SVG yükleyebilirsiniz.");
            if (file.Length > 3 * 1024 * 1024)
                throw new InvalidOperationException("Görsel en fazla 3 MB olabilir.");

            var folder = Path.Combine(_environment.WebRootPath, "uploads", "cars");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid():N}{ext}";
            await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/cars/{fileName}";
        }

        private void DeleteImage(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/"))
                return;
            var path = Path.Combine(_environment.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}
