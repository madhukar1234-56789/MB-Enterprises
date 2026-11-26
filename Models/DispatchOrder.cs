using System;
using System.ComponentModel.DataAnnotations;

namespace MB_Enterprises.Models
{
    public class DispatchOrder
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Select a product.")]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required(ErrorMessage = "Select an available vehicle.")]
        public int VehicleId { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        [Required]
        [Range(1, 50000, ErrorMessage = "Quantity must be at least 1.")]
        public int QuantityDispatched { get; set; }

        [Required(ErrorMessage = "Destination city/hub is required.")]
        public string Destination { get; set; }

        public DateTime DispatchDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "In-Transit"; // In-Transit, Delivered
    }
}