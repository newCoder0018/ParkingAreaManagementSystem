using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private ParkingAreaEntities db = new ParkingAreaEntities();

        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index", "User");

            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            var allFloors = db.Floors.ToList();
            var allSpots = db.ParkingSpots.ToList();

            int totalCapacity = allFloors.Sum(f => f.Capacity);
            int occupiedSpots = allSpots.Count(s => s.IsOccupied);
            int emptySpots = totalCapacity - occupiedSpots;
            if (emptySpots < 0) emptySpots = 0;

            ViewBag.FloorCount = allFloors.Count;
            ViewBag.TotalCapacity = totalCapacity;
            ViewBag.EmptySpots = emptySpots;
            ViewBag.OccupiedSpots = occupiedSpots;
            ViewBag.EmptyPercent = totalCapacity > 0
                ? (int)Math.Round((double)emptySpots * 100 / totalCapacity)
                : 0;

            ViewBag.ActiveSubCount = db.Subscriptions.Count(s =>
                (s.Status == "Active" || s.Status == "Aktif") &&
                s.StartTime <= now &&
                s.EndTime >= today);

            var floorStats = new List<FloorStatItem>();
            foreach (var f in allFloors)
            {
                int fTotal = f.Capacity;
                int fOccupied = allSpots.Count(s => s.FloorId == f.FloorId && s.IsOccupied);
                int fEmpty = fTotal - fOccupied;
                if (fEmpty < 0) fEmpty = 0;
                int percent = fTotal > 0
                    ? (int)Math.Round((double)fOccupied * 100 / fTotal)
                    : 0;

                floorStats.Add(new FloorStatItem
                {
                    FloorName = f.FloorName,
                    Total = fTotal,
                    Occupied = fOccupied,
                    Empty = fEmpty,
                    Percent = percent
                });
            }
            ViewBag.FloorStats = floorStats;

            var recentEntries = db.EntryExits
                .Include("Vehicle")
                .Include("ParkingSpot")
                .OrderByDescending(e => e.EntryTime)
                .Take(5)
                .ToList();
            ViewBag.RecentEntries = recentEntries;

            int todayIn = db.EntryExits.Count(e =>
                e.EntryTime >= today && e.EntryTime < tomorrow);

            int todayOut = db.EntryExits.Count(e =>
                e.ExitTime.HasValue && e.ExitTime.Value >= today && e.ExitTime.Value < tomorrow);

            decimal todayRevenue = db.EntryExits
                .Where(e => e.IsCompleted &&
                            e.ExitTime.HasValue &&
                            e.ExitTime.Value >= today &&
                            e.ExitTime.Value < tomorrow)
                .Sum(e => e.TotalFee) ?? 0m;

            ViewBag.TodayIn = todayIn;
            ViewBag.TodayOut = todayOut;
            ViewBag.TodayRevenue = todayRevenue;

            var subNotifications = db.Subscriptions
                .Include("Vehicle")
                .OrderByDescending(s => s.StartTime)
                .Take(3)
                .ToList();
            ViewBag.SubNotifications = subNotifications;

            return View();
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