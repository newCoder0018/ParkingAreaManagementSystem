using Microsoft.AspNetCore.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class SubscriptionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
