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
        public ActionResult Login()
        {
            return View();
        }

        // Giriþ Ýþlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Lütfen kullanýcý adý ve þifre girin.");
                return View();
            }

            string trimmedInput = username.Trim();

            // Hem kullanýcý adý hem e-posta ile giriþ yapýlabilir
            var user = db.Users.FirstOrDefault(u =>
                (u.Username == trimmedInput || u.Email == trimmedInput) && u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanýcý adý/e-posta veya þifre hatalý.");
                return View();
            }

            Session["UserID"] = user.Id;
            Session["Role"] = user.Role;

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction("Index", "User");
        }

        // Yeni Kullanýcý Kaydý
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Kullanýcý adý, e-posta ve þifre boþ býrakýlamaz.";
                return RedirectToAction("Login");
            }

            string trimmedUsername = username.Trim();
            string trimmedEmail = email.Trim();

            if (db.Users.Any(u => u.Username == trimmedUsername))
            {
                TempData["Error"] = "Bu kullanýcý adý zaten alýnmýþ.";
                return RedirectToAction("Login");
            }

            if (db.Users.Any(u => u.Email == trimmedEmail))
            {
                TempData["Error"] = "Bu e-posta adresi zaten kayýtlý.";
                return RedirectToAction("Login");
            }

            var newUser = new User();
            newUser.Username = trimmedUsername;
            newUser.Email = trimmedEmail;
            newUser.Password = password;
            newUser.Role = "User";

            db.Users.Add(newUser);
            db.SaveChanges();

            // Oturumu otomatik baþlat ve kullanýcý paneline yönlendir
            Session["UserID"] = newUser.Id;
            Session["Role"] = newUser.Role;

            return RedirectToAction("Index", "User");
        }

        // Þifremi Unuttum
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string username, string email, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["Error"] = "Lütfen tüm alanlarý doldurun.";
                return RedirectToAction("Login");
            }

            string trimmedUsername = username.Trim();
            string trimmedEmail = email.Trim();

            var user = db.Users.FirstOrDefault(u => u.Username == trimmedUsername && u.Email == trimmedEmail);

            if (user == null)
            {
                TempData["Error"] = "Kullanýcý adý ve e-posta eþleþmedi.";
                return RedirectToAction("Login");
            }

            if (user.Role == "Admin")
            {
                TempData["Error"] = "Admin þifresi bu ekrandan sýfýrlanamaz.";
                return RedirectToAction("Login");
            }

            user.Password = newPassword;
            db.SaveChanges();

            TempData["Success"] = "Þifreniz baþarýyla güncellendi! Giriþ yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // Çýkýþ Yap
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
