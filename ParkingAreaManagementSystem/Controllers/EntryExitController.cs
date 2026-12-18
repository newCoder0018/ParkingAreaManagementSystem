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
            return Session["UserID"] != null;
        }

        private bool IsAdmin()
        {
            return Session["Role"]?.ToString() == "Admin";
        }

        // Listeleme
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

            ViewBag.Vehicles = new SelectList(db.Vehicles.ToList(), "Id", "LicensePlate");
            ViewBag.AvailableSpots = new SelectList(
                db.ParkingSpots.Where(s => !s.IsOccupied).ToList(),
                "SpotId",
                "SpotCode"
            );

            return View(records);
        }

        // Yeni Giriş Kaydı
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EntryExit entryExit)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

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
                entryExit.HourlyRate = 50;

            spot.IsOccupied = true;
            db.Entry(spot).State = EntityState.Modified;

            db.EntryExits.Add(entryExit);
            db.SaveChanges();

            TempData["Success"] = "Araç girişi kaydedildi ve park yeri dolu olarak işaretlendi.";
            return RedirectToAction("Index");
        }

        // Çıkış Yapma ve Ücret Hesaplama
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
                TempData["Error"] = "Bu araç zaten çıkış yapmış.";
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

            TempData["Success"] = $"Araç çıkışı tamamlandı. Toplam Ücret: {record.TotalFee:N2} ₺";
            return RedirectToAction("Index");
        }

        // Kayıt Silme (Sadece Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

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