
using Microsoft.EntityFrameworkCore;
using ParkingAreaManagementSystem.Models;

namespace ParkingAreaManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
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