using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHome.Web.Common;
using SmartHome.Web.Infrastructure;
using SmartHome.Web.Services.Interfaces;
using SmartHome.Web.ViewModels.MaintenanceLogs;

namespace SmartHome.Web.Controllers
{
    [Authorize]
    public class MaintenanceLogsController : Controller
    {
        private readonly IMaintenanceLogService maintenanceLogService;

        public MaintenanceLogsController(IMaintenanceLogService maintenanceLogService)
        {
            this.maintenanceLogService = maintenanceLogService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int deviceId)
        {
            var model = await maintenanceLogService.GetCreateModelAsync(deviceId);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceLogFormModel model)
        {
            // Проверяваме, че устройството от скритото поле наистина съществува
            string? deviceName = await maintenanceLogService.GetDeviceNameAsync(model.DeviceId);
            if (deviceName == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.DeviceName = deviceName;
                return View(model);
            }

            await maintenanceLogService.CreateAsync(model, User.GetId());
            TempData[TempDataKeys.Success] = "Записът за поддръжка беше добавен.";

            return RedirectToAction(nameof(DevicesController.Details), "Devices", new { id = model.DeviceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (result, deviceId) = await maintenanceLogService.DeleteAsync(
                id, User.GetId(), User.IsInRole(RoleNames.Administrator));

            switch (result)
            {
                case OwnedDeleteResult.NotFound:
                    return NotFound();
                case OwnedDeleteResult.Forbidden:
                    return Forbid();
                default:
                    TempData[TempDataKeys.Success] = "Записът за поддръжка беше изтрит.";
                    return RedirectToAction(nameof(DevicesController.Details), "Devices", new { id = deviceId });
            }
        }
    }
}