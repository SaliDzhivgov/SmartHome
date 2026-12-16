using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using static SmartHome.Web.Common.ValidationConstants;

namespace SmartHome.Web.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(UserDisplayNameMaxLength)]
        public string? DisplayName { get; set; }
    }
}