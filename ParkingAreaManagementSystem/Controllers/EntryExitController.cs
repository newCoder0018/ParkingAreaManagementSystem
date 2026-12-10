using Microsoft.AspNetCore.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class EntryExitController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
