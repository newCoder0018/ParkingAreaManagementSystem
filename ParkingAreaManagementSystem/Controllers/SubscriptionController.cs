using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class  SubscriptionController : Controller
    {
        private AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var subscriptions = db.Subscriptions.Include(s => s.Vehicle).ToList();
            //öğrenn
            ViewBag.ActiveCount = subscriptions.Count(s => s.Status == "Active");
            ViewBag.ExpiredCount = subscriptions.Count(s => s.Status == "Expired");
            ///öğren
            return View(subscriptions);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.VehicleId = new SelectList(db.Vehicles, "Id", "License");
            return View();

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Subscription subscription)
        {
            if (ModelState.IsValid)
            {

                db.Subscriptions.Add(subscription);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.VehicleId = new SelectList(db.Vehicles, "Id", "LicensePlate", subscription.VehicleId);
            return View(subscription);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return HttpNotFound();
            }


            Subscription subscription = db.Subscriptions.Find(id);
            if (subscription == null)
            {
                return HttpNotFound();
            }

            ViewBag.VehicleId = new SelectList(db.Vehicles, "Id", "LicensePlate", subscription.VehicleId);
            return View(subscription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(Subscription subscription)
        {
            if (ModelState.IsValid)
            {

                db.Entry(subscription).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.VehicleId = new SelectList(db.Vehicles, "Id", "LicensePlate", subscription.VehicleId);
            return View(subscription);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {

            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Index");
            }

            if (id == null)
            {

                return HttpNotFound();
            }

            Subscription subscription = db.Subscriptions.Include(s => s.Vehicle).FirstOrDefault(s => s.Id == id);

            if(subscription == null)
            {
                return HttpNotFound();
            }
            return View(subscription);

        }



        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Index");
            }
            Subscription subscription = db.Subscriptions.Find(id);
            db.Subscriptions.Remove(subscription);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }



}
