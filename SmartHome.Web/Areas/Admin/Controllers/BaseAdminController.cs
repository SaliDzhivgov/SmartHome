using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHome.Web.Common;

namespace SmartHome.Web.Areas.Admin.Controllers
{
    
    [Area(AreaNames.Admin)]
    [Authorize(Roles = RoleNames.Administrator)]
    public abstract class BaseAdminController : Controller
    {
    }
}