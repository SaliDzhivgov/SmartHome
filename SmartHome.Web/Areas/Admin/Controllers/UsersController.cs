using Microsoft.AspNetCore.Mvc;
using SmartHome.Web.Common;
using SmartHome.Web.Infrastructure;
using SmartHome.Web.Services.Interfaces;

namespace SmartHome.Web.Areas.Admin.Controllers
{
    public class UsersController : BaseAdminController
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await userService.GetAllAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote(string id)
        {
            var result = await userService.PromoteToAdministratorAsync(id);
            return HandleResult(result, "Потребителят получи администраторски права.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demote(string id)
        {
            var result = await userService.DemoteFromAdministratorAsync(id, User.GetId());
            return HandleResult(result, "Администраторските права бяха премахнати.");
        }

        private IActionResult HandleResult(RoleChangeResult result, string successMessage)
        {
            switch (result)
            {
                case RoleChangeResult.NotFound:
                    return NotFound();
                case RoleChangeResult.CannotChangeOwnRole:
                    TempData[TempDataKeys.Error] = "Не можете да премахнете собствените си администраторски права.";
                    break;
                case RoleChangeResult.NoChange:
                    TempData[TempDataKeys.Error] = "Ролята на потребителя не беше променена.";
                    break;
                default:
                    TempData[TempDataKeys.Success] = successMessage;
                    break;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}