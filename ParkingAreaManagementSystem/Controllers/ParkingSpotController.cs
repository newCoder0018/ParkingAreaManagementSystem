using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class ParkingSpotController : Controller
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

        public ActionResult Index(int? floorId)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var query = db.ParkingSpots.Include(p => p.Floor).AsQueryable();

            if (floorId.HasValue)
            {
                query = query.Where(p => p.FloorId == floorId.Value);
            }

            ViewBag.Floors = new SelectList(db.Floors.ToList(), "FloorId", "FloorName", floorId);
            return View(query.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ParkingSpot spot)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(spot.SpotCode))
            {
                TempData["Error"] = "Park kodu boş bırakılamaz.";
                return RedirectToAction("Index");
            }

            var floor = db.Floors
                .Include(f => f.ParkingSpots)
                .FirstOrDefault(f => f.FloorId == spot.FloorId);

            if (floor == null)
            {
                ModelState.AddModelError("FloorId", "Selected floor was not found.");
            }
            else if (floor.ParkingSpots.Count >= floor.Capacity)
            {
                TempData["Error"] = $"Seçilen kat ({floor.FloorName}) maksimum kapasitesine ({floor.Capacity}) ulaşmış.";
                return RedirectToAction("Index");
            }

            spot.SpotCode = spot.SpotCode.Trim().ToUpper();
            spot.IsOccupied = false;

            if (ModelState.IsValid)
            {
                db.ParkingSpots.Add(spot);
                db.SaveChanges();
                TempData["Success"] = "Park alanı başarıyla eklendi.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ParkingSpot spot)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(spot.SpotCode))
            {
                TempData["Error"] = "Park kodu boş bırakılamaz.";
                return RedirectToAction("Index");
            }

            spot.SpotCode = spot.SpotCode.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(spot.SpotCode))
                ModelState.AddModelError("SpotCode", "Spot code is required.");
            else if (spot.SpotCode.Length > 20)
                ModelState.AddModelError("SpotCode", "Spot code cannot exceed 20 characters.");

            if (string.IsNullOrWhiteSpace(spot.SpotType))
                ModelState.AddModelError("SpotType", "Spot type is required.");
            else if (spot.SpotType.Length > 30)
                ModelState.AddModelError("SpotType", "Spot type cannot exceed 30 characters.");

            if (ModelState.IsValid)
            {
                db.Entry(spot).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Park alanı güncellendi.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var spot = db.ParkingSpots.Find(id);
            if (spot == null)
                return HttpNotFound();

            if (spot.IsOccupied)
            {
                TempData["Error"] = "Dolu bir park alanı silinemez.";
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