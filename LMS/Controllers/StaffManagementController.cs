using BLL.AdminManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Staff")]
    public class StaffManagementController : Controller
    {
        private readonly IStaffManagementService _service;

        public StaffManagementController(IStaffManagementService service)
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

            var model = await _service.GetStaffManagementAsync();

            return View("~/Views/Admin/Staff.cshtml", model);
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffViewModel newStaff)
        {
            if (!IsSystemAdmin() || !TryGetUserId(out int userId))
                return Forbid();

            if (!ModelState.IsValid)
            {
                var page = await _service.GetStaffManagementAsync();
                page.NewStaff = newStaff;

                return View("~/Views/Admin/Staff.cshtml", page);
            }

            try
            {
                await _service.CreateStaffAsync(userId, newStaff);
                TempData["SuccessMessage"] =
                    "Staff account created successfully.";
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
            int targetUserId,
            bool isActive)
        {
            if (!IsSystemAdmin() || !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool updated = await _service.SetStaffStatusAsync(
                    userId, targetUserId, isActive);

                TempData[updated ? "SuccessMessage" : "ErrorMessage"] =
                    updated
                        ? (isActive
                            ? "Staff activated successfully."
                            : "Staff deactivated successfully.")
                        : "Staff account was not found.";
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
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            if (!IsSystemAdmin() || !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool transferred = await _service.TransferStaffAsync(
                    userId, targetUserId, newLibraryId, reason);

                TempData[transferred ? "SuccessMessage" : "ErrorMessage"] =
                    transferred
                        ? "Staff transferred successfully."
                        : "Staff account was not found.";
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

        [HttpPost("Promote")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote(
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            if (!IsSystemAdmin() || !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool promoted =
                    await _service.PromoteStaffToLibraryManagerAsync(
                        userId, targetUserId, newLibraryId, reason);

                TempData[promoted ? "SuccessMessage" : "ErrorMessage"] =
                    promoted
                        ? "Staff promoted to Library Manager successfully."
                        : "Staff account was not found.";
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

        [HttpPost("Demote")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demote(
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            if (!IsSystemAdmin() || !TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool demoted =
                    await _service.DemoteLibraryManagerToStaffAsync(
                        userId, targetUserId, newLibraryId, reason);

                TempData[demoted ? "SuccessMessage" : "ErrorMessage"] =
                    demoted
                        ? "Library Manager transferred to Staff successfully."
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
    }
}