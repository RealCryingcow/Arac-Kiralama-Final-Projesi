using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Mapping;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaAPI.Controllers
{
    public class HomeController : BaseController
    {
        private readonly CarRepository _carRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LocationRepository _locationRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly UserRepository _userRepository;

        public HomeController(CarRepository carRepository, CategoryRepository categoryRepository, LocationRepository locationRepository,
            ReviewRepository reviewRepository, UserRepository userRepository)
        {
            _carRepository = carRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var locations = await _locationRepository.GetWithCarsAsync(true);
            var reviews = await _reviewRepository.Query()
                .Include(r => r.User)
                .Include(r => r.Car)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();

            return Ok(new HomeDto
            {
                FeaturedCars = (await _carRepository.GetFeaturedAsync(6)).Select(c => c.ToListDto()).ToList(),
                Categories = await _categoryRepository.GetWithCountsAsync(),
                Locations = locations.Select(l => l.ToDto()).ToList(),
                LatestReviews = reviews.Select(r => r.ToDto()).ToList(),
                TotalCars = await _carRepository.CountAsync(c => c.IsActive),
                TotalLocations = locations.Count,
                TotalCustomers = await _userRepository.CountCustomersAsync()
            });
        }
    }
}
