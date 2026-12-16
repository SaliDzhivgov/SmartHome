using System.ComponentModel.DataAnnotations;
using static SmartHome.Web.Common.ErrorMessages;
using static SmartHome.Web.Common.ValidationConstants;

namespace SmartHome.Web.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Display(Name = "Име")]
        [Required(ErrorMessage = Required)]
        [StringLength(UserDisplayNameMaxLength, MinimumLength = UserDisplayNameMinLength, ErrorMessage = LengthBetween)]
        public string DisplayName { get; set; } = string.Empty;

        [Display(Name = "Имейл")]
        [Required(ErrorMessage = Required)]
        [EmailAddress(ErrorMessage = InvalidEmail)]
        [StringLength(UserEmailMaxLength, ErrorMessage = MaxLength)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Парола")]
        [Required(ErrorMessage = Required)]
        [StringLength(PasswordMaxLength, MinimumLength = PasswordMinLength, ErrorMessage = LengthBetween)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Потвърди паролата")]
        [Required(ErrorMessage = Required)]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = PasswordsDoNotMatch)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}