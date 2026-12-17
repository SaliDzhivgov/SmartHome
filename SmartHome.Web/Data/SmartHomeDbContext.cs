using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartHome.Web.Data.Entities;

namespace SmartHome.Web.Data
{
    public class SmartHomeDbContext : IdentityDbContext<ApplicationUser>
    {
        public SmartHomeDbContext(DbContextOptions<SmartHomeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Manufacturer> Manufacturers { get; set; } = null!;

        public DbSet<Device> Devices { get; set; } = null!;

        public DbSet<MaintenanceLog> MaintenanceLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Първо Identity конфигурацията (ключове на AspNetUsers, AspNetRoles и т.н.)
            base.OnModelCreating(modelBuilder);

            // След това нашите конфигурации от папка Data/Configurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartHomeDbContext).Assembly);
        }
    }
}