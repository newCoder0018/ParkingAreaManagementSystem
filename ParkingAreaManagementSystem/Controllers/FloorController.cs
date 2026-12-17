using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class FloorController : Controller
    {
        private AppDbContext db = new AppDbContext();

        private bool IsLoggedIn()
        {
            return Session["UserId"] != null;
        }

        private bool IsAdmin()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin";
        }

        public ActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var floors = db.Floors
                .Include(f => f.ParkingSpots)
                .ToList();

            var occupancyRates = new Dictionary<int, int>();
            var occupiedCounts = new Dictionary<int, int>();

            foreach (var floor in floors)
            {
                int occupied = floor.ParkingSpots != null ? floor.ParkingSpots.Count(s => s.IsOccupied) : 0;
                int rate = floor.Capacity > 0
                    ? (int)((double)occupied / floor.Capacity * 100)
                    : 0;

                occupiedCounts[floor.FloorId] = occupied;
                occupancyRates[floor.FloorId] = rate;
            }

            ViewBag.OccupiedCounts = occupiedCounts;
            ViewBag.OccupancyRates = occupancyRates;
            return View(floors);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Floor floor)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(floor.FloorName))
                ModelState.AddModelError("FloorName", "Floor name is required.");
            else if (floor.FloorName.Length > 50)
                ModelState.AddModelError("FloorName", "Floor name cannot exceed 50 characters.");

            if (floor.Capacity < 1 || floor.Capacity > 500)
                ModelState.AddModelError("Capacity", "Capacity must be between 1 and 500.");

            if (floor.Description != null && floor.Description.Length > 200)
                ModelState.AddModelError("Description", "Description cannot exceed 200 characters.");

            if (ModelState.IsValid)
            {
                db.Floors.Add(floor);
                db.SaveChanges();
                TempData["Success"] = "Floor added successfully.";
                return RedirectToAction("Index");
            }

            return View(floor);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var floor = db.Floors.Find(id);
            if (floor == null)
                return HttpNotFound();

            return View(floor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Floor floor)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(floor.FloorName))
                ModelState.AddModelError("FloorName", "Floor name is required.");
            else if (floor.FloorName.Length > 50)
                ModelState.AddModelError("FloorName", "Floor name cannot exceed 50 characters.");

            if (floor.Capacity < 1 || floor.Capacity > 500)
                ModelState.AddModelError("Capacity", "Capacity must be between 1 and 500.");

            if (floor.Description != null && floor.Description.Length > 200)
                ModelState.AddModelError("Description", "Description cannot exceed 200 characters.");

            if (ModelState.IsValid)
            {
                db.Entry(floor).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Floor updated successfully.";
                return RedirectToAction("Index");
            }

            return View(floor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var floor = db.Floors
                .Include(f => f.ParkingSpots)
                .FirstOrDefault(f => f.FloorId == id);

            if (floor == null)
                return HttpNotFound();

            if (floor.ParkingSpots != null && floor.ParkingSpots.Any())
            {
                TempData["Error"] = "Cannot delete this floor because it still has parking spots.";
                return RedirectToAction("Index");
            }

            db.Floors.Remove(floor);
            db.SaveChanges();
            TempData["Success"] = "Floor deleted successfully.";
            return RedirectToAction("Index");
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