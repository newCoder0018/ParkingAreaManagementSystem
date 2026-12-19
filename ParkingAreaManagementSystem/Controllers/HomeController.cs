using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            // Normal kullanıcıysa kendi paneline gönder
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index", "User");

            // 1. Üst Kartlar (Veritabanından canlı sayılar)
            var allFloors = db.Floors.ToList();
            var allSpots = db.ParkingSpots.ToList();

            int totalCapacity = allSpots.Count;
            int occupiedSpots = 0;

            foreach (var spot in allSpots)
            {
                if (spot.IsOccupied)
                    occupiedSpots++;
            }

            int emptySpots = totalCapacity - occupiedSpots;

            ViewBag.FloorCount = allFloors.Count;
            ViewBag.TotalCapacity = totalCapacity;
            ViewBag.EmptySpots = emptySpots;
            ViewBag.OccupiedSpots = occupiedSpots;

            if (totalCapacity > 0)
                ViewBag.EmptyPercent = (emptySpots * 100) / totalCapacity;
            else
                ViewBag.EmptyPercent = 0;

            ViewBag.ActiveSubCount = db.Subscriptions.Count(s => s.Status == "Active");

            // 2. Kat Bazlı Doluluk Durumu
            var floorStats = new List<FloorStatItem>();
            foreach (var f in allFloors)
            {
                int fTotal = 0;
                int fOccupied = 0;

                foreach (var spot in allSpots)
                {
                    if (spot.FloorId == f.FloorId)
                    {
                        fTotal++;
                        if (spot.IsOccupied)
                            fOccupied++;
                    }
                }

                int percent = 0;
                if (fTotal > 0)
                    percent = (fOccupied * 100) / fTotal;

                var item = new FloorStatItem();
                item.FloorName = f.FloorName;
                item.Total = fTotal;
                item.Occupied = fOccupied;
                item.Empty = fTotal - fOccupied;
                item.Percent = percent;

                floorStats.Add(item);
            }
            ViewBag.FloorStats = floorStats;

            // 3. Son Giriş / Çıkış Hareketleri (Son 5 kayıt)
            var recentEntries = db.EntryExits.Include("Vehicle").Include("ParkingSpot")
                                  .OrderByDescending(e => e.EntryTime)
                                  .Take(5)
                                  .ToList();
            ViewBag.RecentEntries = recentEntries;

            // 4. Günlük Özet (Bugünün tarihine göre)
            DateTime today = DateTime.Today;
            var allEntries = db.EntryExits.ToList();

            int todayIn = 0;
            int todayOut = 0;
            decimal todayRevenue = 0;

            foreach (var entry in allEntries)
            {
                if (entry.EntryTime.Date == today)
                    todayIn++;

                if (entry.ExitTime.HasValue && entry.ExitTime.Value.Date == today)
                {
                    todayOut++;
                    if (entry.IsCompleted && entry.TotalFee.HasValue)
                        todayRevenue = todayRevenue + entry.TotalFee.Value;
                }
            }

            ViewBag.TodayIn = todayIn;
            ViewBag.TodayOut = todayOut;
            ViewBag.TodayRevenue = todayRevenue;

            // 5. Abonelik Durum Bildirimleri (Son 3 abonelik)
            var subNotifications = db.Subscriptions.Include("Vehicle")
                                     .OrderByDescending(s => s.StartTime)
                                     .Take(3)
                                     .ToList();
            ViewBag.SubNotifications = subNotifications;

            return View();
        }
    }
}
