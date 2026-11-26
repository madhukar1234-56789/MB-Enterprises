using System.ComponentModel.DataAnnotations;

namespace MB_Enterprises.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SKU code is required.")]
        [StringLength(20)]
        public string SKU { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Reorder level must be at least 1.")]
        public int ReorderLevel { get; set; }

        [Required]
        public string WarehouseZone { get; set; }
    }
}