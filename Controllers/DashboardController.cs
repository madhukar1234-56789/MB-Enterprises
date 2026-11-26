using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using MB_Enterprises.Data;

namespace MB_Enterprises.Controllers
{
    public class DashboardController : Controller
    {
        private AppDBContext db = new AppDBContext();

        public ActionResult Index()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalStockUnits = db.Products.Sum(p => (int?)p.Quantity) ?? 0;
            ViewBag.TotalVehicles = db.Vehicles.Count();
            ViewBag.AvailableVehicles = db.Vehicles.Count(v => v.Status == "Available");
            ViewBag.InTransitVehicles = db.Vehicles.Count(v => v.Status == "In-Transit");
            ViewBag.ActiveDispatches = db.DispatchOrders.Count(d => d.Status == "In-Transit");

            ViewBag.RecentDispatches = db.DispatchOrders
                .Include(d => d.Product)
                .Include(d => d.Vehicle)
                .OrderByDescending(d => d.DispatchDate)
                .Take(5)
                .ToList();

            var lowStockItems = db.Products
                .Where(p => p.Quantity <= p.ReorderLevel)
                .ToList();

            return View(lowStockItems);
        }
    }
}