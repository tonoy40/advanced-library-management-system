using ALMS.Web.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ALMS.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        [Authorize(Roles = AppRoles.Member)]
        public IActionResult Member()
        {
            return View();
        }

        [Authorize(Roles = AppRoles.Librarian)]
        public IActionResult Librarian()
        {
            return View();
        }

        [Authorize(Roles = AppRoles.Administrator)]
        public IActionResult Administrator()
        {
            return View();
        }
    }
}