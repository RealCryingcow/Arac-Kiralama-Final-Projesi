using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    [Authorize(Roles = RoleNames.Panel)]
    public class DashboardController : BaseController
    {
        private readonly CarRepository _carRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly MessageRepository _messageRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly UserRepository _userRepository;

        public DashboardController(CarRepository carRepository, ReservationRepository reservationRepository, MessageRepository messageRepository,
            ReviewRepository reviewRepository, UserRepository userRepository)
        {
            _carRepository = carRepository;
            _reservationRepository = reservationRepository;
            _messageRepository = messageRepository;
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return Ok(new DashboardDto
            {
                TotalCars = await _carRepository.CountAsync(),
                ActiveCars = await _carRepository.CountAsync(c => c.IsActive),
                TotalUsers = await _userRepository.CountAsync(),
                PendingReservations = await _reservationRepository.CountAsync(r => r.Status == ReservationStatus.Beklemede),
                ActiveRentals = await _reservationRepository.CountAsync(r => r.Status == ReservationStatus.Kirada),
                TotalReservations = await _reservationRepository.CountAsync(),
                UnreadMessages = await _messageRepository.CountAsync(m => !m.IsRead),
                PendingReviews = await _reviewRepository.CountAsync(r => !r.IsApproved),
                MonthRevenue = await _reservationRepository.GetRevenueAsync(monthStart),
                TotalRevenue = await _reservationRepository.GetRevenueAsync()
            });
        }

        [HttpGet("charts")]
        public async Task<IActionResult> GetCharts()
        {
            return Ok(await _reservationRepository.GetChartAsync(6));
        }
    }
}
