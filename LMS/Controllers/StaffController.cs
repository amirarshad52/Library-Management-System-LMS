using BLL.Dashboard;
using BLL.Books;
using BLL.Loans;
using BLL.AccountProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IAccountProfileService _profileService;

        public StaffController(
            IDashboardService dashboardService,
            IBookService bookService,
            ILoanService loanService,
            IAccountProfileService profileService)
        {
            _dashboardService = dashboardService;
            _bookService = bookService;
            _loanService = loanService;
            _profileService = profileService;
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
                await _dashboardService.GetStaffDashboardAsync(userId);

            return View("~/Views/Staff/Index.cshtml", dashboard);
        }

        // Books
        [HttpGet]
        public async Task<IActionResult> Books(string? search)
        {
            var books = await _bookService.GetBooksAsync(search);

            return View("~/Views/Staff/Books.cshtml", books);
        }

        // Loan History
        [HttpGet]
        public async Task<IActionResult> History()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var loans = await _loanService.GetLoansAsync(userId, true);

            return View("~/Views/Staff/History.cshtml", loans);
        }

        // Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var profile =
                await _profileService.GetRoleProfileAsync(
                    userId,
                    "Staff");

            if (profile == null)
                return NotFound();

            return View("~/Views/Staff/Profile.cshtml", profile);
        }
    }
}