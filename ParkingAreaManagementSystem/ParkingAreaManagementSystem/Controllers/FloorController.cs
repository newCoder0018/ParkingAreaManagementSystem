using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class FloorController : Controller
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

            return RedirectToAction("Index", "ParkingSpot");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Floor floor)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            if (string.IsNullOrWhiteSpace(floor.FloorName) || floor.Capacity <= 0)
            {
                TempData["Error"] = "Kat adı boş olamaz ve kapasite 0'dan büyük olmalıdır.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            floor.FloorName = floor.FloorName.Trim();
            floor.Description = string.IsNullOrWhiteSpace(floor.Description) ? null : floor.Description.Trim();

            if (floor.FloorName.Length > 50)
            {
                TempData["Error"] = "Kat adı en fazla 50 karakter olabilir.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (floor.Description != null && floor.Description.Length > 200)
            {
                TempData["Error"] = "Açıklama en fazla 200 karakter olabilir.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (db.Floors.Any(f => f.FloorName == floor.FloorName))
            {
                TempData["Error"] = "Bu kat adı zaten kayıtlı.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (ModelState.IsValid)
            {
                db.Floors.Add(floor);
                db.SaveChanges();
                TempData["Success"] = "Kat başarıyla eklendi.";
            }
            else
            {
                TempData["Error"] = "Girilen bilgiler geçersiz.";
            }

            return RedirectToAction("Index", "ParkingSpot");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Floor floor)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var existing = db.Floors
                .Include(f => f.ParkingSpots)
                .FirstOrDefault(f => f.FloorId == floor.FloorId);

            if (existing == null)
            {
                TempData["Error"] = "Düzenlenecek kat bulunamadı.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (string.IsNullOrWhiteSpace(floor.FloorName) || floor.Capacity <= 0)
            {
                TempData["Error"] = "Kat adı boş olamaz ve kapasite 0'dan büyük olmalıdır.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            string trimmedName = floor.FloorName.Trim();
            string trimmedDesc = string.IsNullOrWhiteSpace(floor.Description) ? null : floor.Description.Trim();

            if (trimmedName.Length > 50)
            {
                TempData["Error"] = "Kat adı en fazla 50 karakter olabilir.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (trimmedDesc != null && trimmedDesc.Length > 200)
            {
                TempData["Error"] = "Açıklama en fazla 200 karakter olabilir.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            if (db.Floors.Any(f => f.FloorName == trimmedName && f.FloorId != floor.FloorId))
            {
                TempData["Error"] = "Bu kat adı başka bir katta kullanılıyor.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            int spotCount = existing.ParkingSpots != null ? existing.ParkingSpots.Count : 0;
            if (floor.Capacity < spotCount)
            {
                TempData["Error"] = $"Kapasite mevcut park alanı sayısından ({spotCount}) küçük olamaz.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            existing.FloorName = trimmedName;
            existing.Capacity = floor.Capacity;
            existing.Description = trimmedDesc;

            db.SaveChanges();
            TempData["Success"] = "Kat bilgileri güncellendi.";
            return RedirectToAction("Index", "ParkingSpot");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var floor = db.Floors
                .Include(f => f.ParkingSpots)
                .FirstOrDefault(f => f.FloorId == id);

            if (floor == null)
                return HttpNotFound();

            if (floor.ParkingSpots != null && floor.ParkingSpots.Any())
            {
                TempData["Error"] = "Bu katta park alanı bulunduğu için silinemez.";
                return RedirectToAction("Index", "ParkingSpot");
            }

            db.Floors.Remove(floor);
            db.SaveChanges();
            TempData["Success"] = "Kat silindi.";
            return RedirectToAction("Index", "ParkingSpot");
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