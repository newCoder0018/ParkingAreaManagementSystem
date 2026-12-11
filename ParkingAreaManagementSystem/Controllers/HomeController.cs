using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: Home/Index (Dashboard Statistics)
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int totalSpots = db.ParkingSpots.Count();
            int occupiedSpots = db.ParkingSpots.Count(s => s.IsOccupied);
            int availableSpots = totalSpots - occupiedSpots;

            ViewBag.TotalFloors = db.Floors.Count();
            ViewBag.TotalVehicles = db.Vehicles.Count();
            ViewBag.TotalSpots = totalSpots;
            ViewBag.OccupiedSpots = occupiedSpots;
            ViewBag.AvailableSpots = availableSpots;
            ViewBag.ActiveParkings = db.EntryExits.Count(e => !e.IsCompleted);

            ViewBag.TodayRevenue = db.EntryExits
                .Where(e => e.IsCompleted && e.ExitTime.HasValue &&
                            DbFunctions.TruncateTime(e.ExitTime) == DbFunctions.TruncateTime(DateTime.Now))
                .Sum(e => (decimal?)e.TotalFee) ?? 0;

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}