using System;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private AppDbContext db = new AppDbContext();

        private User GetCurrentUser()
        {
            if (Session["UserID"] == null) return null;
            int userId = Convert.ToInt32(Session["UserID"]);
            return db.Users.Find(userId);
        }

        // 1. Özet / Ana Sayfa
        public ActionResult Index()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = user.Username;

            // Tüm park yerlerini ve katları tek seferde belleğe al (DataReader hatasını önler)
            var allSpots = db.ParkingSpots.ToList();
            var allFloors = db.Floors.ToList();

            var totalSpots = allSpots.Count;
            var emptySpots = allSpots.Count(p => !p.IsOccupied);
            var occupiedSpots = totalSpots - emptySpots;

            ViewBag.TotalSpots = totalSpots;
            ViewBag.EmptySpots = emptySpots;
            ViewBag.OccupiedSpots = occupiedSpots;
            ViewBag.EmptyPercent = totalSpots > 0 ? (int)Math.Round((double)emptySpots * 100 / totalSpots) : 0;
            ViewBag.VehicleCount = db.Vehicles.Count(v => v.OwnerName == user.Username);
            ViewBag.ActiveSubCount = db.Subscriptions.Count(s => s.Vehicle.OwnerName == user.Username && s.Status == "Active");

            // Kat bazlı doluluk listesi
            var floorStats = allFloors.Select(f =>
            {
                var fSpots = allSpots.Where(p => p.FloorId == f.FloorId).ToList();
                var fTotal = fSpots.Count;
                var fOccupied = fSpots.Count(p => p.IsOccupied);
                return new FloorStatItem
                {
                    FloorName = f.FloorName,
                    Total = fTotal,
                    Occupied = fOccupied,
                    Empty = fTotal - fOccupied,
                    Percent = fTotal > 0 ? (int)Math.Round((double)fOccupied * 100 / fTotal) : 0
                };
            }).ToList();
            ViewBag.FloorStats = floorStats;

            var mySubs = db.Subscriptions.Include("Vehicle")
                           .Where(s => s.Vehicle.OwnerName == user.Username)
                           .OrderByDescending(s => s.StartTime)
                           .Take(5)
                           .ToList();
            ViewBag.MySubscriptions = mySubs;

            return View();
        }

        // 2. Kendi Araçlarını Listele
        public ActionResult MyVehicles()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicles = db.Vehicles.Where(v => v.OwnerName == user.Username).ToList();
            return View(vehicles);
        }

        // 2b. Yeni Araç Ekle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddVehicle(string licensePlate, string phoneNumber, string vehicleType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(licensePlate))
            {
                var vehicle = new Vehicle
                {
                    LicensePlate = licensePlate.Trim().ToUpper(),
                    OwnerName = user.Username,
                    PhoneNumber = phoneNumber?.Trim(),
                    VehicleType = string.IsNullOrWhiteSpace(vehicleType) ? "Otomobil" : vehicleType
                };
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
                TempData["Success"] = "Araç başarıyla eklendi.";
            }

            return RedirectToAction("MyVehicles");
        }

        // 2c. Araç Düzenleme Ekranını Aç (GET)
        [HttpGet]
        public ActionResult EditVehicle(int id)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == id && v.OwnerName == user.Username);
            if (vehicle == null)
                return RedirectToAction("MyVehicles");

            return View(vehicle);
        }

        // 2d. Araç Düzenlemeyi Kaydet (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditVehicle(int id, string licensePlate, string phoneNumber, string vehicleType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == id && v.OwnerName == user.Username);
            if (vehicle != null && !string.IsNullOrWhiteSpace(licensePlate))
            {
                vehicle.LicensePlate = licensePlate.Trim().ToUpper();
                vehicle.PhoneNumber = phoneNumber?.Trim();
                vehicle.VehicleType = string.IsNullOrWhiteSpace(vehicleType) ? "Otomobil" : vehicleType;
                db.SaveChanges();
                TempData["Success"] = "Araç bilgileri güncellendi.";
            }

            return RedirectToAction("MyVehicles");
        }

        // 2e. Araç Sil (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteVehicle(int id)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == id && v.OwnerName == user.Username);
            if (vehicle != null)
            {
                var relatedSubs = db.Subscriptions.Where(s => s.VehicleId == vehicle.Id).ToList();
                if (relatedSubs.Any())
                {
                    db.Subscriptions.RemoveRange(relatedSubs);
                }

                db.Vehicles.Remove(vehicle);
                db.SaveChanges();
                TempData["Success"] = "Araç başarıyla silindi.";
            }

            return RedirectToAction("MyVehicles");
        }

        // 3. Kendi Aboneliklerini Gör
        public ActionResult MySubscriptions()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            ViewBag.MyVehicles = new SelectList(
                db.Vehicles.Where(v => v.OwnerName == user.Username).ToList(),
                "Id",
                "LicensePlate"
            );

            var subs = db.Subscriptions.Include("Vehicle")
                         .Where(s => s.Vehicle.OwnerName == user.Username)
                         .OrderByDescending(s => s.StartTime)
                         .ToList();

            return View(subs);
        }

        // 3b. Ödeme Ekranını Aç (GET)
        [HttpGet]
        public ActionResult Payment(int vehicleId, string planType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == vehicleId && v.OwnerName == user.Username);
            if (vehicle == null)
                return RedirectToAction("MySubscriptions");

            decimal price = planType == "Haftalık" ? 100m : (planType == "Yıllık" ? 3000m : 300m);

            ViewBag.VehicleId = vehicle.Id;
            ViewBag.LicensePlate = vehicle.LicensePlate;
            ViewBag.PlanType = planType;
            ViewBag.Price = price;

            return View();
        }

        // 3c. Ödemeyi Tamamla ve Aboneliği Kaydet (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompletePayment(int vehicleId, string planType, string cardHolder, string cardNumber, string expiryDate, string cvv)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == vehicleId && v.OwnerName == user.Username);
            if (vehicle == null)
                return RedirectToAction("MySubscriptions");

            if (string.IsNullOrWhiteSpace(cardHolder) || string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(expiryDate) || string.IsNullOrWhiteSpace(cvv))
            {
                TempData["Error"] = "Lütfen tüm kart bilgilerini eksiksiz doldurun.";
                return RedirectToAction("Payment", new { vehicleId, planType });
            }

            DateTime start = DateTime.Now;
            DateTime end = planType == "Haftalık" ? start.AddDays(7) : (planType == "Yıllık" ? start.AddYears(1) : start.AddMonths(1));
            decimal price = planType == "Haftalık" ? 100m : (planType == "Yıllık" ? 3000m : 300m);

            var sub = new Subscription
            {
                VehicleId = vehicle.Id,
                PlanType = planType,
                StartTime = start,
                EndTime = end,
                Price = price,
                Status = "Active"
            };

            db.Subscriptions.Add(sub);
            db.SaveChanges();

            TempData["Success"] = $"{vehicle.LicensePlate} plakalı araç için {planType} abonelik ödemeniz ({price:C2}) başarıyla alındı!";
            return RedirectToAction("MySubscriptions");
        }

        // 4. Boş Park Alanları (Genel izleme)
        public ActionResult AvailableSpots()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var spots = db.ParkingSpots.Include("Floor").ToList();
            return View(spots);
        }
    }

    public class FloorStatItem
    {
        public string FloorName { get; set; }
        public int Total { get; set; }
        public int Occupied { get; set; }
        public int Empty { get; set; }
        public int Percent { get; set; }
    }
}
