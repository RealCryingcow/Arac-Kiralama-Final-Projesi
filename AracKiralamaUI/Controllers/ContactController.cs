using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
