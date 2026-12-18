using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class SubscriptionController : Controller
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

        // Paket türüne göre sabit fiyat döndürür
        private decimal GetPlanPrice(string planType)
        {
            switch (planType)
            {
                case "Aylık":
                    return 900;
                case "3 Aylık":
                    return 2500;
                case "Yıllık":
                    return 8000;
                default:
                    return 0;
            }
        }

        // Listeleme
        public ActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var subscriptions = db.Subscriptions.Include(s => s.Vehicle).ToList();
            ViewBag.Vehicles = new SelectList(db.Vehicles.ToList(), "Id", "LicensePlate");

            return View(subscriptions);
        }

        // Yeni Abonelik Ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Subscription subscription)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            subscription.Price = GetPlanPrice(subscription.PlanType);

            if (subscription.EndTime < subscription.StartTime || subscription.Price <= 0)
            {
                TempData["Error"] = "Bitiş tarihi başlangıçtan önce olamaz ve geçerli bir paket türü seçilmelidir.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(subscription.Status))
                subscription.Status = "Active";

            if (ModelState.IsValid)
            {
                db.Subscriptions.Add(subscription);
                db.SaveChanges();
                TempData["Success"] = "Abonelik başarıyla eklendi.";
            }

            return RedirectToAction("Index");
        }

        // Abonelik Düzenleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Subscription subscription)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            subscription.Price = GetPlanPrice(subscription.PlanType);

            if (subscription.EndTime < subscription.StartTime || subscription.Price <= 0)
            {
                TempData["Error"] = "Bitiş tarihi başlangıçtan önce olamaz ve geçerli bir paket türü seçilmelidir.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                db.Entry(subscription).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Abonelik güncellendi.";
            }

            return RedirectToAction("Index");
        }

        // Abonelik Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!IsAdmin())
            {
                TempData["Error"] = "Bu işlem için yönetici yetkisi gereklidir.";
                return RedirectToAction("Index");
            }

            var subscription = db.Subscriptions.Find(id);
            if (subscription != null)
            {
                db.Subscriptions.Remove(subscription);
                db.SaveChanges();
                TempData["Success"] = "Abonelik silindi.";
            }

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