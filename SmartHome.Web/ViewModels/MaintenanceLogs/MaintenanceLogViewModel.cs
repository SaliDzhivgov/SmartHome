namespace SmartHome.Web.ViewModels.MaintenanceLogs
{
    public class MaintenanceLogViewModel
    {
        public int Id { get; set; }

        public int DeviceId { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime PerformedOn { get; set; }

        public decimal? Cost { get; set; }

        public string CreatedById { get; set; } = null!;

        public string CreatedByName { get; set; } = null!;
    }
}