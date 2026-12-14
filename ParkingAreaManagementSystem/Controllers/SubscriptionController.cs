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
    }



}