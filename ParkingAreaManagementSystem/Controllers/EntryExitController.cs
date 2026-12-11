using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class EntryExitController : Controller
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

        // GET: EntryExit (Lists all entry/exit records)
        public ActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var records = db.EntryExits
                .Include(e => e.Vehicle)
                .Include(e => e.ParkingSpot)
                .Include(e => e.ParkingSpot.Floor)
                .OrderBy(e => e.IsCompleted)
                .ThenByDescending(e => e.EntryTime)
                .ToList();

            return View(records);
        }

        // GET: EntryExit/Create (Vehicle Entry Form)
        [HttpGet]
        public ActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            ViewBag.Vehicles = new SelectList(db.Vehicles.ToList(), "Id", "LicensePlate");
            ViewBag.AvailableSpots = new SelectList(
                db.ParkingSpots.Where(s => !s.IsOccupied).ToList(),
                "SpotId",
                "SpotCode"
            );

            return View();
        }

        // POST: EntryExit/Create (Starts parking & marks spot as Occupied)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EntryExit entryExit)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var spot = db.ParkingSpots.Find(entryExit.SpotId);
            if (spot == null || spot.IsOccupied)
            {
                ModelState.AddModelError("SpotId", "Selected parking spot is not available.");
            }

            if (ModelState.IsValid)
            {
                entryExit.EntryTime = DateTime.Now;
                entryExit.ExitTime = null;
                entryExit.TotalFee = null;
                entryExit.IsCompleted = false;

                if (entryExit.HourlyRate <= 0)
                    entryExit.HourlyRate = 50;

                spot.IsOccupied = true;
                db.Entry(spot).State = EntityState.Modified;

                db.EntryExits.Add(entryExit);
                db.SaveChanges();

                TempData["Success"] = "Vehicle entry recorded and parking spot marked as occupied.";
                return RedirectToAction("Index");
            }

            ViewBag.Vehicles = new SelectList(db.Vehicles.ToList(), "Id", "LicensePlate", entryExit.VehicleId);
            ViewBag.AvailableSpots = new SelectList(
                db.ParkingSpots.Where(s => !s.IsOccupied).ToList(),
                "SpotId",
                "SpotCode",
                entryExit.SpotId
            );
            return View(entryExit);
        }

        // POST: EntryExit/Exit/5 (Completes exit, calculates fee & frees parking spot)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Exit(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var record = db.EntryExits
                .Include(e => e.ParkingSpot)
                .FirstOrDefault(e => e.EntryExitId == id);

            if (record == null)
                return HttpNotFound();

            if (record.IsCompleted)
            {
                TempData["Error"] = "This vehicle has already exited.";
                return RedirectToAction("Index");
            }

            record.ExitTime = DateTime.Now;
            double totalHours = (record.ExitTime.Value - record.EntryTime).TotalHours;
            int billedHours = (int)Math.Ceiling(totalHours);
            if (billedHours < 1)
                billedHours = 1;

            record.TotalFee = billedHours * record.HourlyRate;
            record.IsCompleted = true;

            if (record.ParkingSpot != null)
            {
                record.ParkingSpot.IsOccupied = false;
                db.Entry(record.ParkingSpot).State = EntityState.Modified;
            }

            db.Entry(record).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = $"Vehicle exit completed. Total Fee: {record.TotalFee:C2}";
            return RedirectToAction("Index");
        }

        // POST: EntryExit/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var record = db.EntryExits
                .Include(e => e.ParkingSpot)
                .FirstOrDefault(e => e.EntryExitId == id);

            if (record == null)
                return HttpNotFound();

            if (!record.IsCompleted && record.ParkingSpot != null)
            {
                record.ParkingSpot.IsOccupied = false;
                db.Entry(record.ParkingSpot).State = EntityState.Modified;
            }

            db.EntryExits.Remove(record);
            db.SaveChanges();
            TempData["Success"] = "Entry/Exit record deleted successfully.";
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