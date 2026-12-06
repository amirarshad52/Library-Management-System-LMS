using BLL.Dashboard;
using BLL.AdminManagement;
using BLL.Reports;
using BLL.AccountProfile;
using Model.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IAdminManagementService _adminManagementService;
        private readonly IReportsService _reportsService;
        private readonly IAccountProfileService _accountProfileService;

        public AdminController(
            IDashboardService dashboardService,
            IAdminManagementService adminManagementService,
            IReportsService reportsService,
            IAccountProfileService accountProfileService)
        {
            _dashboardService = dashboardService;
            _adminManagementService = adminManagementService;
            _reportsService = reportsService;
            _accountProfileService = accountProfileService;
        }

        public async Task<IActionResult> Index()
        {
            if (!IsSystemAdmin())
                return Forbid();

            var dashboard =
                await _dashboardService.GetSystemAdminDashboardAsync();

            ViewBag.TotalBooks = dashboard.TotalBooks;
            ViewBag.TotalLibraries = dashboard.TotalLibraries;
            ViewBag.TotalCopies = dashboard.TotalCopies;
            ViewBag.CurrentlyBorrowed = dashboard.CurrentlyBorrowed;
            ViewBag.Libraries = dashboard.Libraries;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Libraries()
        {
            if (!IsSystemAdmin())
                return Forbid();

            var model =
                await _adminManagementService.GetLibrariesAsync();

            return View("~/Views/Admin/Libraries.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLibrary(
            LibraryManagementViewModel model)
        {
            if (!IsSystemAdmin())
                return Forbid();

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId))
            {
                return Forbid();
            }

            if (model?.NewLibrary == null)
            {
                TempData["ErrorMessage"] =
                    "Invalid library information.";

                return RedirectToAction(nameof(Libraries));
            }

            if (!ModelState.IsValid)
            {
                var page =
                    await _adminManagementService.GetLibrariesAsync();

                page.NewLibrary = model.NewLibrary;

                return View("~/Views/Admin/Libraries.cshtml", page);
            }

            try
            {
                await _adminManagementService.CreateLibraryAsync(
                    userId,
                    model.NewLibrary);

                TempData["SuccessMessage"] =
                    "Library created successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Libraries));
        }

        [HttpGet]
        public IActionResult Books()
        {
            if (!IsSystemAdmin())
                return Forbid();

            return View("~/Views/Admin/Books.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            if (!IsSystemAdmin())
                return Forbid();

            var model =
                await _reportsService.GetSystemReportsAsync();

            return View("~/Views/Admin/Reports.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!IsSystemAdmin())
                return Forbid();

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int userId))
            {
                return Forbid();
            }

            var model =
                await _accountProfileService.GetAdminProfileAsync(userId);

            if (model == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/Profile.cshtml", model);
        }

        private bool IsSystemAdmin()
        {
            return string.Equals(
                User.FindFirst("IsMainAdmin")?.Value,
                "true",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}