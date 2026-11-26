using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using MB_Enterprises.Data;

namespace MB_Enterprises.Controllers
{
    public class ReportsController : Controller
    {
        private AppDBContext db = new AppDBContext();

        public ActionResult Index()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Products = db.Products.ToList();
            ViewBag.Vehicles = db.Vehicles.ToList();
            ViewBag.Dispatches = db.DispatchOrders.Include(d => d.Product).Include(d => d.Vehicle).ToList();
            return View();
        }

        public FileContentResult ExportInventoryCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("SKU,Product Name,Category,Warehouse Zone,Quantity,Reorder Level,Status");

            foreach (var p in db.Products.ToList())
            {
                string status = p.Quantity <= p.ReorderLevel ? "Low Stock" : "Healthy";
                sb.AppendLine($"{p.SKU},{p.Name},{p.Category},{p.WarehouseZone},{p.Quantity},{p.ReorderLevel},{status}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "MB_Enterprises_Inventory_Report.csv");
        }
    }
}