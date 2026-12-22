using System;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private ParkingAreaEntities db = new ParkingAreaEntities();

        private User GetCurrentUser()
        {
            if (Session["UserID"] == null) return null;
            int userId = Convert.ToInt32(Session["UserID"]);
            return db.Users.Find(userId);
        }

        private decimal GetPlanPrice(string planType)
        {
            if (planType == "Haftalık")
                return 100m;
            else if (planType == "Aylık")
                return 300m;
            else if (planType == "3 Aylık")
                return 2500m;
            else if (planType == "Yıllık")
                return 3000m;
            else
                return 0m;
        }

        public ActionResult Index()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = user.Username;

            var allSpots = db.ParkingSpots.ToList();
            var allFloors = db.Floors.ToList();

            var totalSpots = allFloors.Sum(f => f.Capacity);
            var occupiedSpots = allSpots.Count(p => p.IsOccupied);
            var emptySpots = totalSpots - occupiedSpots;
            if (emptySpots < 0) emptySpots = 0;

            ViewBag.TotalSpots = totalSpots;
            ViewBag.EmptySpots = emptySpots;
            ViewBag.OccupiedSpots = occupiedSpots;
            ViewBag.EmptyPercent = totalSpots > 0 ? (int)Math.Round((double)emptySpots * 100 / totalSpots) : 0;
            ViewBag.VehicleCount = db.Vehicles.Count(v => v.OwnerName == user.Username);
            ViewBag.ActiveSubCount = db.Subscriptions.Count(s => s.Vehicle.OwnerName == user.Username && s.Status == "Active");

            var floorStats = allFloors.Select(f =>
            {
                var fSpots = allSpots.Where(p => p.FloorId == f.FloorId).ToList();
                var fTotal = f.Capacity;
                var fOccupied = fSpots.Count(p => p.IsOccupied);
                var fEmpty = fTotal - fOccupied;
                if (fEmpty < 0) fEmpty = 0;
                return new FloorStatItem
                {
                    FloorName = f.FloorName,
                    Total = fTotal,
                    Occupied = fOccupied,
                    Empty = fEmpty,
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

        public ActionResult MyVehicles()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicles = db.Vehicles.Where(v => v.OwnerName == user.Username).ToList();
            return View(vehicles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddVehicle(string licensePlate, string phoneNumber, string vehicleType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            string cleanPlate = licensePlate?.Trim().ToUpper();
            string cleanPhone = phoneNumber?.Replace(" ", "").Trim();

            if (string.IsNullOrWhiteSpace(cleanPlate) || cleanPlate.Length < 5 || cleanPlate.Length > 15)
            {
                TempData["Error"] = "Lütfen geçerli bir plaka (5-15 karakter) girin.";
                return RedirectToAction("MyVehicles");
            }

            if (string.IsNullOrWhiteSpace(cleanPhone) || cleanPhone.Length != 11 || !cleanPhone.StartsWith("05") || !cleanPhone.All(char.IsDigit))
            {
                TempData["Error"] = "Lütfen 11 haneli (05...) geçerli bir telefon numarası girin.";
                return RedirectToAction("MyVehicles");
            }

            if (db.Vehicles.Any(v => v.LicensePlate == cleanPlate))
            {
                TempData["Error"] = "Bu plaka zaten sistemde kayıtlı.";
                return RedirectToAction("MyVehicles");
            }

            var vehicle = new Vehicle
            {
                LicensePlate = cleanPlate,
                OwnerName = user.Username,
                PhoneNumber = cleanPhone,
                VehicleType = string.IsNullOrWhiteSpace(vehicleType) ? "Otomobil" : vehicleType
            };
            db.Vehicles.Add(vehicle);
            db.SaveChanges();
            TempData["Success"] = "Araç başarıyla eklendi.";

            return RedirectToAction("MyVehicles");
        }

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditVehicle(int id, string licensePlate, string phoneNumber, string vehicleType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == id && v.OwnerName == user.Username);
            if (vehicle == null)
                return RedirectToAction("MyVehicles");

            string cleanPlate = licensePlate?.Trim().ToUpper();
            string cleanPhone = phoneNumber?.Replace(" ", "").Trim();

            if (string.IsNullOrWhiteSpace(cleanPlate) || cleanPlate.Length < 5 || cleanPlate.Length > 15)
            {
                TempData["Error"] = "Lütfen geçerli bir plaka (5-15 karakter) girin.";
                return RedirectToAction("MyVehicles");
            }

            if (string.IsNullOrWhiteSpace(cleanPhone) || cleanPhone.Length != 11 || !cleanPhone.StartsWith("05") || !cleanPhone.All(char.IsDigit))
            {
                TempData["Error"] = "Lütfen 11 haneli (05...) geçerli bir telefon numarası girin.";
                return RedirectToAction("MyVehicles");
            }

            if (db.Vehicles.Any(v => v.LicensePlate == cleanPlate && v.Id != vehicle.Id))
            {
                TempData["Error"] = "Bu plaka başka bir araçta kayıtlı.";
                return RedirectToAction("MyVehicles");
            }

            vehicle.LicensePlate = cleanPlate;
            vehicle.PhoneNumber = cleanPhone;
            vehicle.VehicleType = string.IsNullOrWhiteSpace(vehicleType) ? "Otomobil" : vehicleType;
            db.SaveChanges();
            TempData["Success"] = "Araç bilgileri güncellendi.";

            return RedirectToAction("MyVehicles");
        }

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

        [HttpGet]
        public ActionResult Payment(int vehicleId, string planType)
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == vehicleId && v.OwnerName == user.Username);
            if (vehicle == null)
                return RedirectToAction("MySubscriptions");

            decimal price = GetPlanPrice(planType);
            if (price <= 0)
            {
                TempData["Error"] = "Geçersiz abonelik paketi seçildi.";
                return RedirectToAction("MySubscriptions");
            }

            ViewBag.VehicleId = vehicle.Id;
            ViewBag.LicensePlate = vehicle.LicensePlate;
            ViewBag.PlanType = planType;
            ViewBag.Price = price;

            return View();
        }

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

            decimal price = GetPlanPrice(planType);
            if (price <= 0)
            {
                TempData["Error"] = "Geçersiz abonelik paketi seçildi.";
                return RedirectToAction("MySubscriptions");
            }

            if (string.IsNullOrWhiteSpace(cardHolder) || string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(expiryDate) || string.IsNullOrWhiteSpace(cvv))
            {
                TempData["Error"] = "Lütfen tüm kart bilgilerini eksiksiz doldurun.";
                return RedirectToAction("Payment", new { vehicleId, planType });
            }

            DateTime start = DateTime.Now;
            DateTime end;
            if (planType == "Haftalık")
                end = start.AddDays(7);
            else if (planType == "3 Aylık")
                end = start.AddMonths(3);
            else if (planType == "Yıllık")
                end = start.AddYears(1);
            else
                end = start.AddMonths(1);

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

            TempData["Success"] = $"{vehicle.LicensePlate} plakalı araç için {planType} abonelik ödemeniz ({price:N2} ₺) başarıyla alındı!";
            return RedirectToAction("MySubscriptions");
        }

        public ActionResult AvailableSpots()
        {
            var user = GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var spots = db.ParkingSpots.Include("Floor").ToList();
            return View(spots);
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

    public class FloorStatItem
    {
        public string FloorName { get; set; }
        public int Total { get; set; }
        public int Occupied { get; set; }
        public int Empty { get; set; }
        public int Percent { get; set; }
    }
}