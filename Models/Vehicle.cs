using System.ComponentModel.DataAnnotations;

namespace MB_Enterprises.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vehicle registration number is required.")]
        [RegularExpression(@"^[A-Z]{2}-\d{2}-[A-Z]{1,2}-\d{4}$", ErrorMessage = "Format must be like GJ-03-AB-1234")]
        public string VehicleNumber { get; set; }

        [Required(ErrorMessage = "Driver name is required.")]
        public string DriverName { get; set; }

        [Required]
        public string VehicleType { get; set; }

        [Range(0.5, 50, ErrorMessage = "Capacity must be between 0.5 and 50 tons.")]
        public double CapacityTons { get; set; }

        public string Status { get; set; } // Available, In-Transit, Maintenance
    }
}