using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private AppDbContext db = new AppDbContext();



        // GET: Default
        [HttpGet]
        public ActionResult Login()
        {

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username==username&& u.Password==password);

            if (user == null)
            {
                ModelState.AddModelError("", "Username or password is wrong");
                return View();
            }

            Session["UserID"]= user.Id;
            Session["Role"]= user.Role;

            return RedirectToAction("index","Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

    }
}