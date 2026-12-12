using DAL.Queries;

using DAL.DB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly StudentControllerQueries _queries;

        public StudentController(LmsDbContext db)
        {
            _queries = new StudentControllerQueries(db);
        }

        // ==========================================
        // STUDENT DASHBOARD
        // ==========================================
        public async Task<IActionResult> Index()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            {
                return Forbid();
            }

            var student = await _queries.GetStudentAsync(userId);

            if (student == null)
                return Forbid();

            var loans = await _queries.GetLoansAsync(student.StudentId);

            var today = DateOnly.FromDateTime(DateTime.Today);

            var viewModel = new StudentDashboardViewModel
            {
                StudentName = student.StudentName,

                ActiveLoans = loans.Count(x =>
                    x.ReturnDate == null),

                OverdueLoans = loans.Count(x =>
                    x.ReturnDate == null &&
                    x.DueDate < today),

                TotalLoans = loans.Count,

                RecentLoans = loans
                    .Take(5)
                    .Select(x => new StudentLoanItemViewModel
                    {
                        LoanId = x.LoanId,
                        BookTitle = x.Copy.Book.Title,
                        CopyCode = x.Copy.CopyCode,
                        LibraryName = x.Copy.Library.LibraryName,
                        IssueDate = x.IssueDate,
                        DueDate = x.DueDate,
                        ReturnDate = x.ReturnDate,

                        Status = x.ReturnDate != null
                            ? "Returned"
                            : x.DueDate < today
                                ? "Overdue"
                                : "Active"
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        // ==========================================
        // STUDENT BOOK CATALOGUE
        // ==========================================
        public async Task<IActionResult> Books(string? search)
        {
            if (!string.IsNullOrWhiteSpace(search)) search = search.Trim();
            var books = await _queries.GetBooksAsync(search);

            ViewBag.Search = search;

            return View(books);
        }

        // ==========================================
        // STUDENT BOOK DETAILS
        // ==========================================
        public async Task<IActionResult> Details(int id)
        {
            var book = await _queries.GetBookAsync(id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // ==========================================
        // STUDENT LOANS REDIRECT
        // ==========================================
        public IActionResult Loans()
        {
            return RedirectToAction(nameof(MyBorrowedBooks));
        }

        // ==========================================
        // MY BORROWED BOOKS
        // ==========================================
        public async Task<IActionResult> MyBorrowedBooks()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            {
                return Forbid();
            }

            var student = await _queries.GetStudentAsync(userId);

            if (student == null)
                return Forbid();

            var borrowedBooks = await _queries.GetBorrowedBooksAsync(student.StudentId);

            return View(borrowedBooks);
        }

        // ==========================================
        // STUDENT LOAN HISTORY
        // ==========================================
        public async Task<IActionResult> History()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            {
                return Forbid();
            }

            var student = await _queries.GetStudentAsync(userId);

            if (student == null)
                return Forbid();

            var history = await _queries.GetHistoryAsync(student.StudentId);

            return View(history);
        }
        // ==========================================
        // STUDENT PROFILE
        // ==========================================
        public async Task<IActionResult> Profile()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            {
                return Forbid();
            }

            var profile = await _queries.GetProfileAsync(userId);

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }
    }
}
