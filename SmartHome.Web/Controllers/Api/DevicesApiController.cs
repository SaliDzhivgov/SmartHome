using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHome.Web.Services.Interfaces;
using SmartHome.Web.ViewModels.Devices;

namespace SmartHome.Web.Controllers.Api
{
    [ApiController]
    [Route("api/devices")]
    [Authorize]
    public class DevicesApiController : ControllerBase
    {
        private readonly IDeviceService deviceService;

        public DevicesApiController(IDeviceService deviceService)
        {
            this.deviceService = deviceService;
        }

        // POST /api/devices/5/toggle
        // AntiForgery token-ът идва в header "RequestVerificationToken"
        [HttpPost("{id:int}/toggle")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult<DeviceToggleResponse>> Toggle(int id)
        {
            bool? isOn = await deviceService.ToggleAsync(id);
            if (isOn == null)
            {
                return NotFound();
            }

            return new DeviceToggleResponse { Id = id, IsOn = isOn.Value };
        }
    }
}