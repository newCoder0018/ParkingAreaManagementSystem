using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingAreaManagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=ParkingAreaDb")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        public DbSet<EntryExit> EntryExits { get; set; }
    }
}