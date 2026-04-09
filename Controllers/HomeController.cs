// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;

namespace SmartAgri.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Farmer")) return RedirectToAction("Dashboard", "Farmer");
                if (User.IsInRole("EquipmentOwner")) return RedirectToAction("Dashboard", "EquipmentOwner");
                if (User.IsInRole("Worker")) return RedirectToAction("Dashboard", "Worker");
            }
            return View();
        }
    }
}
