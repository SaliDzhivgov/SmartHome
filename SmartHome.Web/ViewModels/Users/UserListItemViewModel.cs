namespace SmartHome.Web.ViewModels.Users
{
    public class UserListItemViewModel
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? DisplayName { get; set; }

        public bool IsAdministrator { get; set; }
    }
}