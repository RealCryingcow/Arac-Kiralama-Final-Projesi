using AracKiralamaUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class AdminCarsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
