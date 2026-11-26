using System.Linq;
using System.Web.Mvc;
using MB_Enterprises.Data;
using MB_Enterprises.Models;

namespace MB_Enterprises.Controllers
{
    public class AccountController : Controller
    {
        private AppDBContext db = new AppDBContext();

        private void EnsureAdminExists()
        {
            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    FullName = "MB Admin",
                    Email = "admin@mbenterprises.com",
                    Password = "admin123",
                    Role = "Admin"
                });
                db.SaveChanges();
            }
        }

        [HttpGet]
        public ActionResult Login()
        {
            EnsureAdminExists();
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.FullName;
                Session["UserRole"] = user.Role;
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}