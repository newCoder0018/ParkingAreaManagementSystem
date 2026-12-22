using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class ParkingSpotController : Controller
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

        public ActionResult Index(int? floorId)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var query = db.ParkingSpots.Include(p => p.Floor).AsQueryable();

            if (floorId.HasValue)
            {
                query = query.Where(p => p.FloorId == floorId.Value);
            }

            var floors = db.Floors.OrderBy(f => f.FloorId).ToList();
            ViewBag.Floors = new SelectList(floors, "FloorId", "FloorName", floorId);
            ViewBag.FloorsList = floors;
            ViewBag.AllSpotsForFloorStats = db.ParkingSpots.ToList();
            ViewBag.ActiveEntries = db.EntryExits
                .Include(e => e.Vehicle)
                .Where(e => e.ExitTime == null)
                .ToList();

            return View(query.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ParkingSpot spot)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            if (string.IsNullOrWhiteSpace(spot.SpotCode))
            {
                TempData["Error"] = "Park kodu boş bırakılamaz.";
                return RedirectToAction("Index");
            }

            string normalizedCode = spot.SpotCode.Trim().ToUpper(CultureInfo.InvariantCulture);
            if (normalizedCode.Length > 20)
            {
                TempData["Error"] = "Park kodu en fazla 20 karakter olabilir.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(spot.SpotType) || spot.SpotType.Trim().Length > 30)
            {
                TempData["Error"] = "Geçerli bir alan tipi seçin.";
                return RedirectToAction("Index");
            }

            if (db.ParkingSpots.Any(p => p.SpotCode == normalizedCode))
            {
                TempData["Error"] = "Bu park kodu zaten kayıtlı.";
                return RedirectToAction("Index");
            }

            var floor = db.Floors
                .Include(f => f.ParkingSpots)
                .FirstOrDefault(f => f.FloorId == spot.FloorId);

            if (floor == null)
            {
                TempData["Error"] = "Seçilen kat bulunamadı.";
                return RedirectToAction("Index");
            }

            if (floor.ParkingSpots.Count >= floor.Capacity)
            {
                TempData["Error"] = $"Seçilen kat ({floor.FloorName}) maksimum kapasitesine ({floor.Capacity}) ulaşmış.";
                return RedirectToAction("Index");
            }

            spot.SpotCode = normalizedCode;
            spot.SpotType = spot.SpotType.Trim();
            spot.IsOccupied = false;

            if (ModelState.IsValid)
            {
                db.ParkingSpots.Add(spot);
                db.SaveChanges();
                TempData["Success"] = "Park alanı başarıyla eklendi.";
            }
            else
            {
                TempData["Error"] = "Girilen bilgiler geçersiz.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ParkingSpot spot)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var existing = db.ParkingSpots.Find(spot.SpotId);
            if (existing == null)
            {
                TempData["Error"] = "Düzenlenecek park alanı bulunamadı.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(spot.SpotCode))
            {
                TempData["Error"] = "Park kodu boş bırakılamaz.";
                return RedirectToAction("Index");
            }

            string normalizedCode = spot.SpotCode.Trim().ToUpper(CultureInfo.InvariantCulture);
            if (normalizedCode.Length > 20)
            {
                TempData["Error"] = "Park kodu en fazla 20 karakter olabilir.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(spot.SpotType) || spot.SpotType.Trim().Length > 30)
            {
                TempData["Error"] = "Geçerli bir alan tipi seçin.";
                return RedirectToAction("Index");
            }

            if (db.ParkingSpots.Any(p => p.SpotCode == normalizedCode && p.SpotId != spot.SpotId))
            {
                TempData["Error"] = "Bu park kodu başka bir alanda kullanılıyor.";
                return RedirectToAction("Index");
            }

            if (existing.FloorId != spot.FloorId)
            {
                var targetFloor = db.Floors
                    .Include(f => f.ParkingSpots)
                    .FirstOrDefault(f => f.FloorId == spot.FloorId);

                if (targetFloor == null)
                {
                    TempData["Error"] = "Seçilen kat bulunamadı.";
                    return RedirectToAction("Index");
                }

                if (targetFloor.ParkingSpots.Count >= targetFloor.Capacity)
                {
                    TempData["Error"] = $"Seçilen kat ({targetFloor.FloorName}) maksimum kapasitesine ({targetFloor.Capacity}) ulaşmış.";
                    return RedirectToAction("Index");
                }

                existing.FloorId = spot.FloorId;
            }

            existing.SpotCode = normalizedCode;
            existing.SpotType = spot.SpotType.Trim();

            db.SaveChanges();
            TempData["Success"] = "Park alanı güncellendi.";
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

            var spot = db.ParkingSpots.Find(id);
            if (spot == null)
                return HttpNotFound();

            if (spot.IsOccupied)
            {
                TempData["Error"] = "Dolu bir park alanı silinemez.";
                return RedirectToAction("Index");
            }

            if (db.EntryExits.Any(e => e.SpotId == id))
            {
                TempData["Error"] = "Bu park alanına ait geçmiş giriş/çıkış kayıtları bulunduğu için silinemez.";
                return RedirectToAction("Index");
            }

            db.ParkingSpots.Remove(spot);
            db.SaveChanges();
            TempData["Success"] = "Park alanı silindi.";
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