using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using MB_Enterprises.Data;
using MB_Enterprises.Models;

namespace MB_Enterprises.Controllers
{
    public class DispatchController : Controller
    {
        private AppDBContext db = new AppDBContext();

        public ActionResult Index()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            var orders = db.DispatchOrders
                .Include(d => d.Product)
                .Include(d => d.Vehicle)
                .OrderByDescending(d => d.DispatchDate)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserEmail"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Products = db.Products.Where(p => p.Quantity > 0).ToList();
            ViewBag.Vehicles = db.Vehicles.Where(v => v.Status == "Available").ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DispatchOrder order)
        {
            var product = db.Products.Find(order.ProductId);
            var vehicle = db.Vehicles.Find(order.VehicleId);

            if (product == null || vehicle == null)
            {
                ModelState.AddModelError("", "Please select both a valid product and an available vehicle.");
            }
            else if (order.QuantityDispatched > product.Quantity)
            {
                ModelState.AddModelError("QuantityDispatched", $"Insufficient stock! Only {product.Quantity} units available in {product.WarehouseZone}.");
            }

            if (ModelState.IsValid)
            {
                // Deduct stock and lock vehicle to In-Transit
                product.Quantity -= order.QuantityDispatched;
                vehicle.Status = "In-Transit";
                order.DispatchDate = DateTime.Now;
                order.Status = "In-Transit";

                db.DispatchOrders.Add(order);
                db.SaveChanges();

                TempData["Success"] = $"Dispatched {order.QuantityDispatched} units of {product.Name} via {vehicle.VehicleNumber} to {order.Destination}.";
                return RedirectToAction("Index");
            }

            ViewBag.Products = db.Products.Where(p => p.Quantity > 0).ToList();
            ViewBag.Vehicles = db.Vehicles.Where(v => v.Status == "Available").ToList();
            return View(order);
        }

        public ActionResult MarkDelivered(int id)
        {
            var order = db.DispatchOrders.Include(d => d.Vehicle).FirstOrDefault(d => d.Id == id);
            if (order != null && order.Status == "In-Transit")
            {
                order.Status = "Delivered";
                if (order.Vehicle != null)
                {
                    order.Vehicle.Status = "Available"; // Release vehicle back to fleet
                }
                db.SaveChanges();
                TempData["Success"] = $"Shipment #{order.Id} marked Delivered. Vehicle is now Available.";
            }
            return RedirectToAction("Index");
        }
    }
}