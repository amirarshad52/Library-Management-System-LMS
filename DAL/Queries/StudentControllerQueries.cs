using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;
namespace DAL.Queries;
public class StudentControllerQueries(LmsDbContext _db)
{
    public async Task<StudentProfile?> GetStudentAsync(int userId) => await _db.StudentProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.UserId == userId);
    public async Task<List<Loan>> GetLoansAsync(int studentId) => await _db.Loans
                .AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Book)
                .Include(x => x.Copy)
                    .ThenInclude(x => x.Library)
                .OrderByDescending(x => x.IssueDate)
                .ToListAsync();
    public async Task<Book?> GetBookAsync(int id) => await _db.Books
                .AsNoTracking()
                .Include(b => b.BookCopies)
                    .ThenInclude(c => c.Library)
                .SingleOrDefaultAsync(b => b.BookId == id);
    public async Task<List<StudentLoanItemViewModel>> GetBorrowedBooksAsync(int studentId) => await _db.Loans
                .AsNoTracking()
                .Where(x =>
                    x.StudentId == studentId &&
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
    public async Task<List<StudentLoanItemViewModel>> GetHistoryAsync(int studentId) => await _db.Loans
                .AsNoTracking()
                .Where(x => x.StudentId == studentId)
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
    public async Task<AdminProfileViewModel?> GetProfileAsync(int userId) => await _db.UserAccounts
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
    public async Task<List<BookListItemViewModel>> GetBooksAsync(string? search)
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

            return await booksQuery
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

    }
}
