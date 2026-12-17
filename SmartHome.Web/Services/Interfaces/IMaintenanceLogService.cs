using SmartHome.Web.Common;
using SmartHome.Web.ViewModels.MaintenanceLogs;

namespace SmartHome.Web.Services.Interfaces
{
    public interface IMaintenanceLogService
    {
        Task<IEnumerable<MaintenanceLogViewModel>> GetForDeviceAsync(int deviceId);

        Task<string?> GetDeviceNameAsync(int deviceId);

        Task<MaintenanceLogFormModel?> GetCreateModelAsync(int deviceId);

        Task<int> CreateAsync(MaintenanceLogFormModel model, string userId);

        Task<(OwnedDeleteResult Result, int DeviceId)> DeleteAsync(int id, string userId, bool isAdministrator);
    }
}