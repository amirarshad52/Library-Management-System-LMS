using BLL.AccountProfile;
using BLL.AdminManagement;
using BLL.Books;
using BLL.Dashboard;
using BLL.Loans;
using BLL.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "LibraryManager")]
    public class LibraryManagerController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IReportsService _reportsService;
        private readonly IAccountProfileService _accountProfileService;
        private readonly ILibraryStaffManagementService _libraryStaffManagementService;

        public LibraryManagerController(
            IDashboardService dashboardService,
            IBookService bookService,
            ILoanService loanService,
            IReportsService reportsService,
            IAccountProfileService accountProfileService,
            ILibraryStaffManagementService libraryStaffManagementService)
        {
            _dashboardService = dashboardService;
            _bookService = bookService;
            _loanService = loanService;
            _reportsService = reportsService;
            _accountProfileService = accountProfileService;
            _libraryStaffManagementService = libraryStaffManagementService;
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }

        // Dashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var dashboard =
                await _dashboardService.GetLibraryManagerDashboardAsync(userId);

            ViewBag.TotalBooks = dashboard.TotalBooks;
            ViewBag.TotalLibraries = dashboard.TotalLibraries;
            ViewBag.TotalCopies = dashboard.TotalCopies;
            ViewBag.CurrentlyBorrowed = dashboard.CurrentlyBorrowed;
            ViewBag.Libraries = dashboard.Libraries;

            return View("~/Views/LibraryManager/Index.cshtml");
        }

        // Books
        [HttpGet]
        public async Task<IActionResult> Books(string? search)
        {
            var books = await _bookService.GetBooksAsync(search);

            ViewBag.Search = search;

            return View(books);
        }

        // Loan History
        [HttpGet]
        public async Task<IActionResult> History()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var loans = await _loanService.GetLoansAsync(
                userId,
                false);

            return View(loans);
        }

        // Library Reports
        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var reports =
                await _reportsService.GetLibraryReportsAsync(userId);

            return View(reports);
        }

        // Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var profile =
                await _accountProfileService.GetRoleProfileAsync(
                    userId,
                    "LibraryManager");

            if (profile == null)
                return NotFound();

            return View(
                "~/Views/LibraryManager/Profile.cshtml",
                profile);
        }

        // Library Manager's Own Library Staff
        [HttpGet]
        public async Task<IActionResult> Staff()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var staff =
                await _libraryStaffManagementService.GetLibraryStaffAsync(
                    userId);

            return View(staff);
        }

        // Activate / Deactivate Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStaffStatus(
            int targetUserId,
            bool isActive)
        {
            if (!TryGetUserId(out int managerUserId))
                return Forbid();

            try
            {
                bool result =
                    await _libraryStaffManagementService
                        .SetLibraryStaffStatusAsync(
                            managerUserId,
                            targetUserId,
                            isActive);

                if (result)
                {
                    TempData["SuccessMessage"] = isActive
                        ? "Staff account activated successfully."
                        : "Staff account deactivated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] =
                        "Staff member was not found in your assigned library.";
                }
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Staff));
        }
    }
}