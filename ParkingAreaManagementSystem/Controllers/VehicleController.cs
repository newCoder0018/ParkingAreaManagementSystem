using System.Linq;
using System.Data.Entity; 
using ParkingAreaManagementSystem.Models;
using System.Web.Mvc;
using System.Runtime.Remoting.Messaging;


namespace ParkingAreaManagementSystem.Controllers
{
    public class VehicleController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {

            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login","Account");
            }

            var vehicle = db.Vehicles.ToList();
            return View(vehicle);
        }


        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login","Account");
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vehicle vehicle) {

            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login","Account");
            }

            if (ModelState.IsValid)
            {
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
                return RedirectToAction("Index");

            }

            return View(vehicle);

        }

        [HttpGet]
         public ActionResult Edit (int? id ) {
            if (Session["UserID"] == null){
                return RedirectToAction("Login", "Account");
            }
            if (id == null)
            {
                return HttpNotFound();
            }

            var vehicle = db.Vehicles.Find(id);
            if (vehicle == null)
            {
                return HttpNotFound();
            }
            return View(vehicle);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Vehicle vehicle)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            if (ModelState.IsValid)
            {
                db.Entry(vehicle).State= EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vehicle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");

            }

            if (Session["Role"]?.ToString() != "Admin")
            {
                TempData["Error"] = "Administrator privileges are required for this operation.";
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
    }
}
