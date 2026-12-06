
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
        private readonly LmsDbContext _db;

        public StudentController(LmsDbContext db)
        {
            _db = db;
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

            var student = await _db.StudentProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.UserId == userId);

            if (student == null)
                return Forbid();

            var loans = await _db.Loans
                .AsNoTracking()
                .Where(x => x.StudentId == student.StudentId)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Book)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Library)
                .OrderByDescending(x => x.IssueDate)
                .ToListAsync();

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
            var booksQuery = _db.Books
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                booksQuery = booksQuery.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    (b.Isbn != null && b.Isbn.Contains(search)));
            }

            var books = await booksQuery
                .OrderBy(b => b.Title)
                .Select(b => new BookListItemViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author,
                    CoverImagePath = b.CoverImagePath,

                    AvailableCopies = _db.BookCopies.Count(c =>
                        c.BookId == b.BookId &&
                        c.Status == "Available")
                })
                .ToListAsync();

            ViewBag.Search = search;

            return View(books);
        }

        // ==========================================
        // STUDENT BOOK DETAILS
        // ==========================================
        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books
                .AsNoTracking()
                .Include(b => b.BookCopies)
                    .ThenInclude(c => c.Library)
                .SingleOrDefaultAsync(b => b.BookId == id);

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

            var student = await _db.StudentProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.UserId == userId);

            if (student == null)
                return Forbid();

            var borrowedBooks = await _db.Loans
                .AsNoTracking()
                .Where(x =>
                    x.StudentId == student.StudentId &&
                    x.ReturnDate == null)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Book)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Library)
                .OrderByDescending(x => x.IssueDate)
                .Select(x => new StudentLoanItemViewModel
                {
                    LoanId = x.LoanId,
                    BookTitle = x.Copy.Book.Title,
                    CopyCode = x.Copy.CopyCode,
                    LibraryName = x.Copy.Library.LibraryName,
                    IssueDate = x.IssueDate,
                    DueDate = x.DueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.DueDate <
                        DateOnly.FromDateTime(DateTime.Today)
                            ? "Overdue"
                            : "Active"
                })
                .ToListAsync();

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

            var student = await _db.StudentProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.UserId == userId);

            if (student == null)
                return Forbid();

            var history = await _db.Loans
                .AsNoTracking()
                .Where(x => x.StudentId == student.StudentId)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Book)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Library)
                .OrderByDescending(x => x.IssueDate)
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
                        : x.DueDate <
                            DateOnly.FromDateTime(DateTime.Today)
                                ? "Overdue"
                                : "Active"
                })
                .ToListAsync();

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

            var profile = await _db.UserAccounts
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    x.Role == "Student")
                .Select(x => new AdminProfileViewModel
                {
                    UserId = x.UserId,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    CreatedAt = x.CreatedAt,
                    IsActive = x.IsActive,
                    IsGoogleLinked =
                        !string.IsNullOrWhiteSpace(x.GoogleSubject)
                })
                .SingleOrDefaultAsync();

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }
    }
}
