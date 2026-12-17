using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartHome.Web.Common;
using SmartHome.Web.Data;
using SmartHome.Web.Data.Entities;
using SmartHome.Web.Services.Interfaces;
using SmartHome.Web.ViewModels.Users;

namespace SmartHome.Web.Services
{
    public class UserService : IUserService
    {
        private readonly SmartHomeDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public UserService(SmartHomeDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<IEnumerable<UserListItemViewModel>> GetAllAsync()
        {
            string? adminRoleId = await dbContext.Roles
                .Where(r => r.Name == RoleNames.Administrator)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            return await dbContext.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .Select(u => new UserListItemViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    DisplayName = u.DisplayName,
                    IsAdministrator = adminRoleId != null &&
                        dbContext.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId)
                })
                .ToListAsync();
        }

        public async Task<RoleChangeResult> PromoteToAdministratorAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RoleChangeResult.NotFound;
            }

            if (await userManager.IsInRoleAsync(user, RoleNames.Administrator))
            {
                return RoleChangeResult.NoChange;
            }

            var result = await userManager.AddToRoleAsync(user, RoleNames.Administrator);
            return result.Succeeded ? RoleChangeResult.Success : RoleChangeResult.NoChange;
        }

        public async Task<RoleChangeResult> DemoteFromAdministratorAsync(string userId, string currentUserId)
        {
            // Администраторът не може сам да си махне правата, за да не остане системата без админ
            if (userId == currentUserId)
            {
                return RoleChangeResult.CannotChangeOwnRole;
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RoleChangeResult.NotFound;
            }

            if (!await userManager.IsInRoleAsync(user, RoleNames.Administrator))
            {
                return RoleChangeResult.NoChange;
            }

            var result = await userManager.RemoveFromRoleAsync(user, RoleNames.Administrator);
            if (!result.Succeeded)
            {
                return RoleChangeResult.NoChange;
            }

            // Всеки потребител трябва да има поне роля User
            if (!await userManager.IsInRoleAsync(user, RoleNames.User))
            {
                await userManager.AddToRoleAsync(user, RoleNames.User);
            }

            return RoleChangeResult.Success;
        }
    }
}