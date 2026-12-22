using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class VehicleController : Controller
    {
        private ParkingAreaEntities db = new ParkingAreaEntities();

        private bool IsAdmin()
        {
            if (Session["Role"] != null && Session["Role"].ToString() == "Admin")
                return true;

            return false;
        }

        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            var vehicles = db.Vehicles.ToList();
            return View(vehicles);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vehicle vehicle)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index", "User");
            }

            if (!BilgilerGecerliMi(vehicle))
            {
                TempData["Error"] = "Lütfen geçerli bir plaka (5-15 karakter), isim (3-30 harf) ve 11 haneli rakam telefon (05...) girin.";
                return RedirectToAction("Index");
            }

            if (db.Vehicles.Any(v => v.LicensePlate == vehicle.LicensePlate))
            {
                TempData["Error"] = "Bu plaka zaten sistemde kayıtlı.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
                TempData["Success"] = "Araç başarıyla eklendi.";
            }
            else
            {
                TempData["Error"] = "Araç eklenemedi. Lütfen bilgileri kontrol edin.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
                return RedirectToAction("Index", "User");

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Vehicle vehicle)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index", "User");
            }

            if (!BilgilerGecerliMi(vehicle))
            {
                TempData["Error"] = "Lütfen geçerli bir plaka (5-15 karakter), isim (3-30 harf) ve 11 haneli rakam telefon (05...) girin.";
                return RedirectToAction("Index");
            }

            if (db.Vehicles.Any(v => v.LicensePlate == vehicle.LicensePlate && v.Id != vehicle.Id))
            {
                TempData["Error"] = "Bu plaka başka bir araçta kayıtlı.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Entry(vehicle).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Araç bilgileri güncellendi.";
            }
            else
            {
                TempData["Error"] = "Araç güncellenemedi. Lütfen bilgileri kontrol edin.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index", "User");
            }

            var vehicle = db.Vehicles.Find(id);
            if (vehicle != null)
            {
                db.Vehicles.Remove(vehicle);
                db.SaveChanges();
                TempData["Success"] = "Araç silindi.";
            }

            return RedirectToAction("Index");
        }

        private bool BilgilerGecerliMi(Vehicle v)
        {
            if (v == null)
                return false;

            if (string.IsNullOrWhiteSpace(v.LicensePlate))
                return false;

            v.LicensePlate = v.LicensePlate.Trim().ToUpper();
            if (v.LicensePlate.Length < 5 || v.LicensePlate.Length > 15)
                return false;

            if (string.IsNullOrWhiteSpace(v.OwnerName))
                return false;

            v.OwnerName = v.OwnerName.Trim();
            if (v.OwnerName.Length < 3 || v.OwnerName.Length > 30)
                return false;

            if (string.IsNullOrWhiteSpace(v.PhoneNumber))
                return false;

            string phone = v.PhoneNumber.Replace(" ", "").Trim();
            if (phone.Length != 11 || !phone.StartsWith("05") || !phone.All(char.IsDigit))
                return false;

            v.PhoneNumber = phone;
            return true;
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
