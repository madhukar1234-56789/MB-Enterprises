using System.Linq;
using System.Web.Mvc;
using MB_Enterprises.Data;
using MB_Enterprises.Models;

namespace MB_Enterprises.Controllers
{
    public class FleetController : Controller
    {
        private AppDBContext db = new AppDBContext();

        public ActionResult Index()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            return View(db.Vehicles.ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vehicle vehicle)
        {
            if (db.Vehicles.Any(v => v.VehicleNumber == vehicle.VehicleNumber))
            {
                ModelState.AddModelError("VehicleNumber", "Vehicle number is already registered.");
            }

            if (ModelState.IsValid)
            {
                vehicle.Status = "Available";
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
                TempData["Success"] = $"Vehicle {vehicle.VehicleNumber} added to fleet.";
                return RedirectToAction("Index");
            }
            return View(vehicle);
        }

        public ActionResult ToggleStatus(int id)
        {
            var vehicle = db.Vehicles.Find(id);
            if (vehicle != null)
            {
                vehicle.Status = vehicle.Status == "Available" ? "Maintenance" : "Available";
                db.SaveChanges();
                TempData["Success"] = $"Vehicle {vehicle.VehicleNumber} marked as {vehicle.Status}.";
            }
            return RedirectToAction("Index");
        }
    }
}