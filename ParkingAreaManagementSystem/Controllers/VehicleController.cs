using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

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
                TempData["Error"] = "Lütfen geçerli bir plaka (örn: 34 ABC 123), isim (en az 3 harf) ve 11 haneli telefon (05...) girin.";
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
                TempData["Error"] = "Lütfen geçerli bir plaka (örn: 34 ABC 123), isim (en az 3 harf) ve 11 haneli telefon (05...) girin.";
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

        // Ortak kontrol ve otomatik formatlama metodu
        private bool BilgilerGecerliMi(Vehicle v)
        {
            if (v == null) return false;

            var trCulture = new CultureInfo("tr-TR");

            // Plaka: 34 ABC 123
            string rawPlate = Regex.Replace((v.LicensePlate ?? "").ToUpperInvariant(), @"[^0-9A-Z]", "");
            var plateMatch = Regex.Match(rawPlate, @"^([0-9]{2})([A-Z]{1,3})([0-9]{2,4})$");
            if (!plateMatch.Success) return false;
            string formattedPlate = $"{plateMatch.Groups[1].Value} {plateMatch.Groups[2].Value} {plateMatch.Groups[3].Value}";

            // Araç Sahibi: İlk harfler büyük (Türkçe uyumlu)
            string cleanOwner = Regex.Replace((v.OwnerName ?? "").Trim(), @"\s+", " ");
            if (cleanOwner.Length < 3) return false;
            string formattedOwner = trCulture.TextInfo.ToTitleCase(cleanOwner.ToLower(trCulture));

            // Telefon: 0555 111 22 33
            string digits = Regex.Replace(v.PhoneNumber ?? "", @"\D", "");
            if (digits.Length != 11 || !digits.StartsWith("05")) return false;
            string formattedPhone = $"{digits.Substring(0, 4)} {digits.Substring(4, 3)} {digits.Substring(7, 2)} {digits.Substring(9, 2)}";

            v.LicensePlate = formattedPlate;
            v.OwnerName = formattedOwner;
            v.PhoneNumber = formattedPhone;
            return true;
        }
    }
}