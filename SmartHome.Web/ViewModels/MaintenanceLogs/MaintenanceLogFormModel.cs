using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SmartHome.Web.Infrastructure;
using static SmartHome.Web.Common.ErrorMessages;
using static SmartHome.Web.Common.ValidationConstants;

namespace SmartHome.Web.ViewModels.MaintenanceLogs
{
    public class MaintenanceLogFormModel
    {
        public int DeviceId { get; set; }

        // Името не идва от формата, а винаги го зарежда сървърът
        [BindNever]
        [ValidateNever]
        public string DeviceName { get; set; } = string.Empty;

        [Display(Name = "Заглавие")]
        [Required(ErrorMessage = Required)]
        [StringLength(MaintenanceTitleMaxLength, MinimumLength = MaintenanceTitleMinLength, ErrorMessage = LengthBetween)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [StringLength(MaintenanceDescriptionMaxLength, ErrorMessage = MaxLength)]
        public string? Description { get; set; }

        [Display(Name = "Дата на извършване")]
        [Required(ErrorMessage = Required)]
        [DataType(DataType.Date)]
        [NotInFuture]
        public DateTime? PerformedOn { get; set; }

        [Display(Name = "Цена (€)")]
        [Range(typeof(decimal), MaintenanceCostMin, MaintenanceCostMax, ErrorMessage = RangeBetween)]
        public decimal? Cost { get; set; }
    }
}