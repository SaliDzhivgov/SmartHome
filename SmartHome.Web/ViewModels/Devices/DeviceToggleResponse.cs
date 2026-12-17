namespace SmartHome.Web.ViewModels.Devices
{
    // Отговорът, който API-то връща като JSON: { "id": 1, "isOn": true }
    public class DeviceToggleResponse
    {
        public int Id { get; set; }

        public bool IsOn { get; set; }
    }
}