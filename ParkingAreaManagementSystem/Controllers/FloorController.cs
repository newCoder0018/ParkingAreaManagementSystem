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

            var floors = db.Floors.Include(f => f.ParkingSpots).ToList();
            return View(floors);
        }

        // Yeni Kat Ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Floor floor)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(floor.FloorName) || floor.Capacity <= 0)
            {
                TempData["Error"] = "Kat adı boş olamaz ve kapasite 0'dan büyük olmalıdır.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Floors.Add(floor);
                db.SaveChanges();
                TempData["Success"] = "Kat başarıyla eklendi.";
            }

            return RedirectToAction("Index");
        }

        // Kat Düzenleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Floor floor)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(floor.FloorName) || floor.Capacity <= 0)
            {
                TempData["Error"] = "Kat adı boş olamaz ve kapasite 0'dan büyük olmalıdır.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Entry(floor).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Kat bilgileri güncellendi.";
            }

            return RedirectToAction("Index");
        }

        // Kat Silme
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
                TempData["Error"] = "Bu katta park alanı bulunduğu için silinemez.";
                return RedirectToAction("Index");
            }

            db.Floors.Remove(floor);
            db.SaveChanges();
            TempData["Success"] = "Kat silindi.";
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