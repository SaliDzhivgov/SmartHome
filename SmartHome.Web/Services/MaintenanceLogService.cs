using Microsoft.EntityFrameworkCore;
using SmartHome.Web.Common;
using SmartHome.Web.Data;
using SmartHome.Web.Data.Entities;
using SmartHome.Web.Services.Interfaces;
using SmartHome.Web.ViewModels.MaintenanceLogs;

namespace SmartHome.Web.Services
{
    public class MaintenanceLogService : IMaintenanceLogService
    {
        private readonly SmartHomeDbContext dbContext;

        public MaintenanceLogService(SmartHomeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MaintenanceLogViewModel>> GetForDeviceAsync(int deviceId)
        {
            return await dbContext.MaintenanceLogs
                .AsNoTracking()
                .Where(m => m.DeviceId == deviceId)
                .OrderByDescending(m => m.PerformedOn)
                .ThenByDescending(m => m.Id)
                .Select(m => new MaintenanceLogViewModel
                {
                    Id = m.Id,
                    DeviceId = m.DeviceId,
                    Title = m.Title,
                    Description = m.Description,
                    PerformedOn = m.PerformedOn,
                    Cost = m.Cost,
                    CreatedById = m.CreatedById,
                    CreatedByName = m.CreatedBy.DisplayName ?? m.CreatedBy.Email ?? string.Empty
                })
                .ToListAsync();
        }

        public async Task<string?> GetDeviceNameAsync(int deviceId)
        {
            return await dbContext.Devices
                .AsNoTracking()
                .Where(d => d.Id == deviceId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync();
        }

        public async Task<MaintenanceLogFormModel?> GetCreateModelAsync(int deviceId)
        {
            string? deviceName = await GetDeviceNameAsync(deviceId);
            if (deviceName == null)
            {
                return null;
            }

            return new MaintenanceLogFormModel
            {
                DeviceId = deviceId,
                DeviceName = deviceName,
                PerformedOn = DateTime.Today
            };
        }

        public async Task<int> CreateAsync(MaintenanceLogFormModel model, string userId)
        {
            var log = new MaintenanceLog
            {
                DeviceId = model.DeviceId,
                Title = model.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                PerformedOn = model.PerformedOn!.Value.Date,
                Cost = model.Cost,
                CreatedById = userId,
                CreatedOn = DateTime.UtcNow
            };

            await dbContext.MaintenanceLogs.AddAsync(log);
            await dbContext.SaveChangesAsync();

            return log.Id;
        }

        public async Task<(OwnedDeleteResult Result, int DeviceId)> DeleteAsync(int id, string userId, bool isAdministrator)
        {
            var log = await dbContext.MaintenanceLogs.FindAsync(id);
            if (log == null)
            {
                return (OwnedDeleteResult.NotFound, 0);
            }

            // Защита от parameter tampering: чужд запис може да изтрие само администратор
            if (!isAdministrator && log.CreatedById != userId)
            {
                return (OwnedDeleteResult.Forbidden, log.DeviceId);
            }

            dbContext.MaintenanceLogs.Remove(log);
            await dbContext.SaveChangesAsync();

            return (OwnedDeleteResult.Deleted, log.DeviceId);
        }
    }
}