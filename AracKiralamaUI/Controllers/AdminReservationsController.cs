using AracKiralamaUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    [Authorize(Roles = Roles.Panel)]
    public class AdminReservationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
