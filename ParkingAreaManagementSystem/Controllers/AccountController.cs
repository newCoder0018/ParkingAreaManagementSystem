using System;
using System.Linq;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: Account/Login
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new User());
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            string cleanUsername = (username ?? "").Trim();

            if (string.IsNullOrEmpty(cleanUsername) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Lütfen kullanýcý adý ve þifrenizi giriniz.");
                return View(new User { Username = cleanUsername });
            }

            var user = db.Users.FirstOrDefault(u => u.Username == cleanUsername && u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanýcý adý veya þifre hatalý.");
                return View(new User { Username = cleanUsername });
            }

            // Hocanýn derste yaptýðý gibi Session deðiþkenlerini atýyoruz
            Session["UserID"] = user.Id;
            Session["Username"] = user.Username;
            Session["Role"] = user.Role;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Role göre yönlendirme (Admin veya Staff)
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View(new User());
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model, string confirmPassword)
        {
            if (string.IsNullOrEmpty(model.Role))
            {
                model.Role = "Staff"; // Varsayýlan rol
            }

            if (model.Password != confirmPassword)
            {
                ModelState.AddModelError("", "Þifreler eþleþmiyor.");
            }

            if (db.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError("Username", "Bu kullanýcý adý zaten alýnmýþ.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            db.Users.Add(model);
            db.SaveChanges();

            Session["UserID"] = model.Id;
            Session["Username"] = model.Username;
            Session["Role"] = model.Role;

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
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