using Microsoft.EntityFrameworkCore;
using SmartHome.Web.Data.Entities;

namespace SmartHome.Web.Data.Seeding
{
    public static class MaintenanceLogSeeder
    {
        public static async Task SeedAsync(SmartHomeDbContext dbContext, IConfiguration configuration)
        {
            if (await dbContext.MaintenanceLogs.AnyAsync())
            {
                return;
            }

            string? adminEmail = configuration["SeedUsers:Admin:Email"];
            string? authorId = await dbContext.Users
                .Where(u => u.Email == adminEmail)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            if (authorId == null)
            {
                return;
            }

            var existingDeviceIds = await dbContext.Devices.Select(d => d.Id).ToListAsync();

            var logs = new List<MaintenanceLog>
            {
                Create(8, "Почистване на филтрите", "Сменени филтри и проверка на фреона.", new DateTime(2024, 6, 15), 80m, authorId),
                Create(8, "Годишна профилактика", null, new DateTime(2025, 6, 10), 120m, authorId),
                Create(3, "Смяна на батериите", null, new DateTime(2024, 10, 1), 12.50m, authorId),
                Create(11, "Обновяване на фърмуера", "Обновена до версия 2.4.1.", new DateTime(2024, 11, 20), null, authorId),
                Create(6, "Почистване на кондензатора", null, new DateTime(2025, 1, 12), 45m, authorId)
            };

            // Само за устройства, които още съществуват
            var validLogs = logs.Where(l => existingDeviceIds.Contains(l.DeviceId)).ToList();

            await dbContext.MaintenanceLogs.AddRangeAsync(validLogs);
            await dbContext.SaveChangesAsync();
        }

        private static MaintenanceLog Create(int deviceId, string title, string? description,
            DateTime performedOn, decimal? cost, string authorId)
            => new MaintenanceLog
            {
                DeviceId = deviceId,
                Title = title,
                Description = description,
                PerformedOn = performedOn,
                Cost = cost,
                CreatedById = authorId,
                CreatedOn = DateTime.UtcNow
            };
    }
}