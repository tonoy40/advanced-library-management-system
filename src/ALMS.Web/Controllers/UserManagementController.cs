using ALMS.Web.Data;
using ALMS.Web.Models.Identity;
using ALMS.Web.Models.Audit;
using ALMS.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ALMS.Web.Controllers
{
    [Authorize(Roles = AppRoles.Administrator)]
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            ChangeAccountStatusViewModel model)
        {
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(model.Reason))
            {
                TempData["Error"] =
                    "Invalid account status information.";

                return RedirectToAction(nameof(Index));
            }

            var adminId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(adminId))
            {
                return Challenge();
            }

            var user = await _userManager.FindByIdAsync(
                model.UserId);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Id == adminId)
            {
                TempData["Error"] =
                    "You cannot change your own account status.";

                return RedirectToAction(nameof(Index));
            }

            if (!model.IsActive &&
                await _userManager.IsInRoleAsync(
                    user, AppRoles.Administrator))
            {
                TempData["Error"] =
                    "Administrator accounts cannot be suspended from this page.";

                return RedirectToAction(nameof(Index));
            }

            if (user.IsActive == model.IsActive)
            {
                TempData["Error"] =
                    "The account already has the selected status.";

                return RedirectToAction(nameof(Index));
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                user.IsActive = model.IsActive;

                var updateResult =
                    await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] =
                        "Account status update failed.";

                    return RedirectToAction(nameof(Index));
                }

                var stampResult =
                    await _userManager.UpdateSecurityStampAsync(user);

                if (!stampResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] =
                        "Account security update failed.";

                    return RedirectToAction(nameof(Index));
                }

                _context.AuditLogs.Add(new AuditLog
                {
                    PerformedByUserId = adminId,
                    TargetUserId = user.Id,

                    Action = model.IsActive
                        ? "ACCOUNT_ACTIVATED"
                        : "ACCOUNT_SUSPENDED",

                    Reason = model.Reason.Trim(),
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] = model.IsActive
                    ? "Account activated successfully."
                    : "Account suspended successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Unable to change account status. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}