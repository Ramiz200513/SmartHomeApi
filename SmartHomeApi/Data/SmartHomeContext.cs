using Microsoft.EntityFrameworkCore;
using SmartHomeApi.Models;

namespace SmartHomeApi.Data
{
    public class SmartHomeContext : DbContext
    {
        public SmartHomeContext(DbContextOptions<SmartHomeContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Home> Homes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Sensor> Sensors { get; set; }
    }
}
