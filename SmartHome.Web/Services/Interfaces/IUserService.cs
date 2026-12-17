using SmartHome.Web.Common;
using SmartHome.Web.ViewModels.Users;

namespace SmartHome.Web.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserListItemViewModel>> GetAllAsync();

        Task<RoleChangeResult> PromoteToAdministratorAsync(string userId);

        Task<RoleChangeResult> DemoteFromAdministratorAsync(string userId, string currentUserId);
    }
}