using System.ComponentModel.DataAnnotations;
using static SmartHome.Web.Common.ErrorMessages;

namespace SmartHome.Web.ViewModels.Account
{
    public class LoginViewModel
    {
        [Display(Name = "Имейл")]
        [Required(ErrorMessage = Required)]
        [EmailAddress(ErrorMessage = InvalidEmail)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Парола")]
        [Required(ErrorMessage = Required)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Запомни ме")]
        public bool RememberMe { get; set; }
    }
}