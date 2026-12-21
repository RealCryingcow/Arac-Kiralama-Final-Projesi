using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        public IActionResult Create(int carId)
        {
            ViewBag.CarId = carId;
            return View();
        }

        public IActionResult My()
        {
            return View();
        }

        public IActionResult Detail(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
