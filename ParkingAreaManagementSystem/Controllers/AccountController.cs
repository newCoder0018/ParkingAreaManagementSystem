using Microsoft.AspNetCore.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
