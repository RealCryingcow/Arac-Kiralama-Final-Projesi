using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    public class CarsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewBag.CarId = id;
            return View();
        }
    }
}
