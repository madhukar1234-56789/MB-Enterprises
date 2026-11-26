using System.Linq;
using System.Web.Mvc;
using MB_Enterprises.Data;
using MB_Enterprises.Models;

namespace MB_Enterprises.Controllers
{
    public class InventoryController : Controller
    {
        private AppDBContext db = new AppDBContext();

        public ActionResult Index()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            return View(db.Products.ToList());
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
        public ActionResult Create(Product product)
        {
            if (db.Products.Any(p => p.SKU == product.SKU))
            {
                ModelState.AddModelError("SKU", "This SKU already exists in the warehouse.");
            }

            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                TempData["Success"] = $"Product {product.Name} ({product.SKU}) added to {product.WarehouseZone}.";
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpPost]
        public ActionResult Restock(int id, int addQty)
        {
            var product = db.Products.Find(id);
            if (product != null && addQty > 0)
            {
                product.Quantity += addQty;
                db.SaveChanges();
                TempData["Success"] = $"Added +{addQty} units to {product.Name}.";
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
                TempData["Success"] = "Product removed from warehouse inventory.";
            }
            return RedirectToAction("Index");
        }
    }
}