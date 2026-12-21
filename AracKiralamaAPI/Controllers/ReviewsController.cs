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
    public class ReviewsController : BaseController
    {
        private readonly ReviewRepository _reviewRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly IHubContext<AdminHub> _hub;

        public ReviewsController(ReviewRepository reviewRepository, ReservationRepository reservationRepository, CarRepository carRepository, IHubContext<AdminHub> hub)
        {
            _reviewRepository = reviewRepository;
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _hub = hub;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReviewDto dto)
        {
            var car = await _carRepository.GetByIdAsync(dto.CarId);
            if (car == null)
                return NotFound(new { message = "Araç bulunamadı." });
            if (!await _reservationRepository.HasCompletedRentalAsync(UserId!, dto.CarId))
                return Fail("Sadece kiralamasını tamamladığınız araçlara yorum yapabilirsiniz.");
            if (await _reviewRepository.AnyAsync(r => r.CarId == dto.CarId && r.UserId == UserId))
                return Fail("Bu araç için zaten yorum yaptınız.");

            var review = new Review { CarId = dto.CarId, UserId = UserId!, Rating = dto.Rating, Comment = dto.Comment.Trim() };
            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
            await _hub.Notify("NewReview", new { id = review.Id, car = $"{car.Brand} {car.Model}", rating = review.Rating, time = DateTime.Now.ToString("HH:mm") });
            return Done("Yorumunuz alındı, onaylandıktan sonra yayınlanacaktır.");
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool pending = false)
        {
            var list = await _reviewRepository.GetListAsync(pending);
            return Ok(list.Select(r => r.ToDto()));
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpPatch("{id:int}/toggle-approve")]
        public async Task<IActionResult> ToggleApprove(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return NotFound(new { message = "Yorum bulunamadı." });

            review.IsApproved = !review.IsApproved;
            _reviewRepository.Update(review);
            await _reviewRepository.SaveChangesAsync();
            return Done(review.IsApproved ? "Yorum yayınlandı." : "Yorum yayından kaldırıldı.", new { value = review.IsApproved });
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return NotFound(new { message = "Yorum bulunamadı." });

            _reviewRepository.Remove(review);
            await _reviewRepository.SaveChangesAsync();
            return Done("Yorum silindi.");
        }
    }
}
