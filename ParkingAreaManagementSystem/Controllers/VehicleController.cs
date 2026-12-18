using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class VehicleController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // Admin kontrolü için yardımcı metot
        private bool IsAdmin()
        {
            if (Session["Role"] != null && Session["Role"].ToString() == "Admin")
                return true;

            return false;
        }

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

            if (!IsAdmin())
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

            if (!IsAdmin())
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

            if (!IsAdmin())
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

        // Sadeleştirilmiş kontrol metodu
        private bool BilgilerGecerliMi(Vehicle v)
        {
            if (v == null)
                return false;

            // Plaka kontrolü
            if (string.IsNullOrWhiteSpace(v.LicensePlate))
                return false;

            v.LicensePlate = v.LicensePlate.Trim().ToUpper();
            if (v.LicensePlate.Length < 5)
                return false;

            // İsim kontrolü (en az 3 karakter)
            if (string.IsNullOrWhiteSpace(v.OwnerName))
                return false;

            v.OwnerName = v.OwnerName.Trim();
            if (v.OwnerName.Length < 3)
                return false;

            // Telefon kontrolü (boşlukları temizle, 05 ile başlamalı ve 11 haneli olmalı)
            if (string.IsNullOrWhiteSpace(v.PhoneNumber))
                return false;

            string phone = v.PhoneNumber.Replace(" ", "").Trim();
            if (phone.Length != 11 || !phone.StartsWith("05"))
                return false;

            v.PhoneNumber = phone;
            return true;
        }
    }
}
