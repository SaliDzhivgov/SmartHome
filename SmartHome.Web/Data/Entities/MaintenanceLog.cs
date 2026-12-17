using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static SmartHome.Web.Common.ValidationConstants;

namespace SmartHome.Web.Data.Entities
{
    // Запис за извършена поддръжка/ремонт на устройство
    public class MaintenanceLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(MaintenanceTitleMaxLength)]
        public string Title { get; set; } = null!;

        [MaxLength(MaintenanceDescriptionMaxLength)]
        public string? Description { get; set; }

        public DateTime PerformedOn { get; set; }

        public decimal? Cost { get; set; }

        public DateTime CreatedOn { get; set; }

        [ForeignKey(nameof(Device))]
        public int DeviceId { get; set; }

        public Device Device { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(CreatedBy))]
        public string CreatedById { get; set; } = null!;

        public ApplicationUser CreatedBy { get; set; } = null!;
    }
}