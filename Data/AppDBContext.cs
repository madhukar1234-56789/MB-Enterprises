using System.Data.Entity;
using MB_Enterprises.Models;

namespace MB_Enterprises.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext() : base("name=MBEnterprisesDB") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<DispatchOrder> DispatchOrders { get; set; }
    }
}