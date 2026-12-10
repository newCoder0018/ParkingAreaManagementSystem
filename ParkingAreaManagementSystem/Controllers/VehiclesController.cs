using Microsoft.AspNetCore.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class VehiclesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
