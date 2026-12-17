using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHome.Web.Data.Entities;

namespace SmartHome.Web.Data.Configurations
{
    public class MaintenanceLogConfiguration : IEntityTypeConfiguration<MaintenanceLog>
    {
        public void Configure(EntityTypeBuilder<MaintenanceLog> builder)
        {
            builder.Property(m => m.Cost).HasPrecision(10, 2);

            // Валидация и на ниво база данни: цената не може да е отрицателна
            builder.ToTable(t => t.HasCheckConstraint("CK_MaintenanceLogs_Cost_NonNegative", "[Cost] >= 0"));

            // При изтриване на устройство се изтрива и историята му
            builder.HasOne(m => m.Device)
                .WithMany(d => d.MaintenanceLogs)
                .HasForeignKey(m => m.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.CreatedBy)
                .WithMany()
                .HasForeignKey(m => m.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(m => new { m.DeviceId, m.PerformedOn });
        }
    }
}