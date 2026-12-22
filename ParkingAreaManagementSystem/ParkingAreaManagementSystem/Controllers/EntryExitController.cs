using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
    {
    public class EntryExitController : Controller
        {
        private ParkingAreaEntities db = new ParkingAreaEntities();

        private bool IsLoggedIn()
            {
            return Session["UserID"] != null;
            }

        private bool IsAdmin()
            {
            return Session["Role"] != null && Session["Role"].ToString() == "Admin";
            }

        public ActionResult Index()
            {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var records = db.EntryExits
                .Include(e => e.Vehicle)
                .Include(e => e.ParkingSpot)
                .Include(e => e.ParkingSpot.Floor)
                .OrderBy(e => e.IsCompleted)
                .ThenByDescending(e => e.EntryTime)
                .ToList();

            ViewBag.Vehicles = new SelectList(db.Vehicles.ToList(), "Id", "LicensePlate");
            ViewBag.AvailableSpots = new SelectList(
                db.ParkingSpots.Where(s => !s.IsOccupied).ToList(),
                "SpotId",
                "SpotCode"
            );

            return View(records);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EntryExit entryExit)
            {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var vehicle = db.Vehicles.Find(entryExit.VehicleId);
            if (vehicle == null)
                {
                TempData["Error"] = "Seçilen araç bulunamadı.";
                return RedirectToAction("Index");
                }

            if (db.EntryExits.Any(e => e.VehicleId == entryExit.VehicleId && !e.IsCompleted))
                {
                TempData["Error"] = "Bu araç zaten otoparkta görünüyor.";
                return RedirectToAction("Index");
                }

            var spot = db.ParkingSpots.Find(entryExit.SpotId);
            if (spot == null || spot.IsOccupied)
                {
                TempData["Error"] = "Seçilen park yeri müsait değil.";
                return RedirectToAction("Index");
                }

            entryExit.EntryTime = DateTime.Now;
            entryExit.ExitTime = null;
            entryExit.TotalFee = null;
            entryExit.IsCompleted = false;

            if (entryExit.HourlyRate <= 0)
                {
                TempData["Error"] = "Saatlik ücret 0'dan büyük olmalıdır.";
                return RedirectToAction("Index");
                }

            spot.IsOccupied = true;
            db.Entry(spot).State = EntityState.Modified;

            db.EntryExits.Add(entryExit);
            db.SaveChanges();

            TempData["Success"] = "Araç girişi kaydedildi ve park yeri dolu olarak işaretlendi.";
            return RedirectToAction("Index");
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Exit(int id)
            {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var record = db.EntryExits
                .Include(e => e.ParkingSpot)
                .FirstOrDefault(e => e.EntryExitId == id);

            if (record == null)
                return HttpNotFound();

            if (record.IsCompleted)
                {
                TempData["Error"] = "Bu araç zaten çıkış yapmış.";
                return RedirectToAction("Index");
                }

            DateTime exitTime = DateTime.Now;
            DateTime exitDate = exitTime.Date;
            record.ExitTime = exitTime;
            double totalHours = (exitTime - record.EntryTime).TotalHours;
            int billedHours = (int)Math.Ceiling(totalHours);
            if (billedHours < 1)
                billedHours = 1;

            bool hasActiveSub = db.Subscriptions.Any(s =>
                s.VehicleId == record.VehicleId &&
                (s.Status == "Active" || s.Status == "Aktif") &&
                s.StartTime <= exitTime &&
                s.EndTime >= exitDate);

            record.TotalFee = hasActiveSub ? 0 : billedHours * record.HourlyRate;
            record.IsCompleted = true;

            if (record.ParkingSpot != null)
                {
                record.ParkingSpot.IsOccupied = false;
                db.Entry(record.ParkingSpot).State = EntityState.Modified;
                }

            db.Entry(record).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = hasActiveSub
                ? "Araç çıkışı tamamlandı. Aktif abonelik nedeniyle ücret: 0,00 ₺"
                : $"Araç çıkışı tamamlandı. Toplam Ücret: {record.TotalFee:N2} ₺";

            return RedirectToAction("Index");
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
            {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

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

            TempData["Success"] = "Giriş/çıkış kaydı silindi.";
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