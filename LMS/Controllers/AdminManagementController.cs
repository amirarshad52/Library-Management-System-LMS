
using BLL.AdminManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/LibraryManagers")]
    public class AdminManagementController : Controller
    {
        private readonly IAdminManagementService _service;

        public AdminManagementController(
            IAdminManagementService service)
        {
            _service = service;
        }

        private bool IsSystemAdmin()
        {
            return string.Equals(
                User.FindFirst("IsMainAdmin")?.Value,
                "true",
                StringComparison.OrdinalIgnoreCase);
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            if (!IsSystemAdmin() || !TryGetUserId(out _))
                return Forbid();

            var model =
                await _service.GetLibraryManagerManagementAsync();

            return View(
                "~/Views/Admin/LibraryManagers.cshtml",
                model);
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateLibraryManagerViewModel newLibraryManager)
        {
            if (!IsSystemAdmin() ||
                !TryGetUserId(out int userId))
                return Forbid();

            if (!ModelState.IsValid)
            {
                var page =
                    await _service.GetLibraryManagerManagementAsync();

                page.NewLibraryManager = newLibraryManager;

                return View(
                    "~/Views/Admin/LibraryManagers.cshtml",
                    page);
            }

            try
            {
                await _service.CreateLibraryManagerAsync(
                    userId,
                    newLibraryManager);

                TempData["SuccessMessage"] =
                    "Library Manager account created successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Transfer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Transfer(
            [FromForm] int targetUserId,
            [FromForm] int newLibraryId,
            [FromForm] string? reason)
        {
            if (!IsSystemAdmin() ||
                !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool transferred =
                    await _service.TransferLibraryManagerAsync(
                        userId,
                        targetUserId,
                        newLibraryId,
                        reason);

                TempData[transferred
                    ? "SuccessMessage"
                    : "ErrorMessage"] =
                    transferred
                        ? "Library Manager transferred successfully."
                        : "Library Manager account was not found.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Status")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            [FromForm] int targetUserId,
            [FromForm] bool isActive)
        {
            if (!IsSystemAdmin() ||
                !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool updated =
                    await _service.SetLibraryManagerStatusAsync(
                        userId,
                        targetUserId,
                        isActive);

                if (updated)
                {
                    TempData["SuccessMessage"] = isActive
                        ? "Library Manager activated successfully."
                        : "Library Manager deactivated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] =
                        "Library Manager account was not found.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
