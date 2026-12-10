using Microsoft.AspNetCore.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class ParkingSpotsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
