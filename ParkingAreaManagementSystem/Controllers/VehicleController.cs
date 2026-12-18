using System.Linq;
using System.Data.Entity;
using ParkingAreaManagementSystem.Models;
using System.Web.Mvc;

namespace ParkingAreaManagementSystem.Controllers
{
    public class VehicleController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // Listeleme
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var vehicles = db.Vehicles.ToList();
            return View(vehicles);
        }

        // Ekleme Sayfası
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // Ekleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vehicle vehicle)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (Session["Role"]?.ToString() != "Admin")
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            if (!BilgilerGecerliMi(vehicle))
            {
                TempData["Error"] = "Lütfen geçerli bir plaka, isim (en az 3 harf) ve 11 haneli telefon (05...) girin.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Düzenleme Sayfası
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (id == null)
                return HttpNotFound();

            var vehicle = db.Vehicles.Find(id);
            if (vehicle == null)
                return HttpNotFound();

            return View(vehicle);
        }

        // Düzenleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Vehicle vehicle)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (Session["Role"]?.ToString() != "Admin")
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            if (!BilgilerGecerliMi(vehicle))
            {
                TempData["Error"] = "Lütfen geçerli bir plaka, isim (en az 3 harf) ve 11 haneli telefon (05...) girin.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Entry(vehicle).State = EntityState.Modified;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Silme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (Session["Role"]?.ToString() != "Admin")
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            var vehicle = db.Vehicles.Find(id);
            if (vehicle != null)
            {
                db.Vehicles.Remove(vehicle);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Tekrar etmemesi için ortak kontrol metodu
        private bool BilgilerGecerliMi(Vehicle v)
        {
            if (v == null) return false;

            string plate = (v.LicensePlate ?? "").Trim().ToUpper();
            string owner = (v.OwnerName ?? "").Trim();
            string phone = (v.PhoneNumber ?? "").Replace(" ", "").Trim();

            if (plate.Length < 5) return false;
            if (owner.Length < 3) return false;
            if (phone.Length != 11 || !phone.StartsWith("05")) return false;

            v.LicensePlate = plate;
            v.OwnerName = owner;
            v.PhoneNumber = phone;
            return true;
        }
    }
}