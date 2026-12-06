
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly LmsDbContext _context;

        public DashboardService(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetSystemAdminDashboardAsync()
        {
            return await BuildLibraryDashboardAsync(null);
        }

        public async Task<DashboardViewModel> GetLibraryManagerDashboardAsync(int adminUserId)
        {
            var assignedLibraryId = await (
                from account in _context.UserAccounts.AsNoTracking()
                join profile in _context.AdminProfiles.AsNoTracking()
                    on account.UserId equals profile.UserId
                where account.UserId == adminUserId
                      && account.Role == "LibraryManager"
                      && profile.LibraryId != null
                select profile.LibraryId
            ).FirstOrDefaultAsync();

            if (!assignedLibraryId.HasValue)
            {
                throw new InvalidOperationException(
                    "Library Manager library assignment was not found.");
            }

            return await BuildLibraryDashboardAsync(assignedLibraryId.Value);
        }

        public async Task<DashboardViewModel> GetStaffDashboardAsync(int staffUserId)
        {
            var staff = await _context.StaffProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == staffUserId);

            if (staff == null)
            {
                throw new InvalidOperationException(
                    "Staff profile was not found.");
            }

            int libraryId = staff.LibraryId;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var library = await _context.Libraries
                .AsNoTracking()
                .Where(x => x.LibraryId == libraryId)
                .Select(x => new LibraryDashboardItemViewModel
                {
                    LibraryId = x.LibraryId,
                    LibraryName = x.LibraryName,
                    TotalBooks = x.BookCopies
                        .Select(c => c.BookId)
                        .Distinct()
                        .Count(),
                    TotalCopies = x.BookCopies.Count(),
                    BorrowedBooks = x.BookCopies.Count(c =>
                        c.Status == "Issued"),
                    ReturnedBooks = _context.Loans.Count(l =>
                        l.Copy.LibraryId == x.LibraryId &&
                        l.ReturnDate != null)
                })
                .FirstOrDefaultAsync();

            if (library == null)
            {
                throw new InvalidOperationException(
                    "Assigned library was not found.");
            }

            var copiesQuery = _context.BookCopies
                .AsNoTracking()
                .Where(x => x.LibraryId == libraryId);

            var loansQuery = _context.Loans
                .AsNoTracking()
                .Where(x => x.Copy.LibraryId == libraryId);

            int totalCopies = await copiesQuery.CountAsync();

            int availableCopies = await copiesQuery
                .CountAsync(x => x.Status == "Available");

            int maintenanceCopies = await copiesQuery
                .CountAsync(x => x.Status == "Maintenance");

            int borrowedCopies = await copiesQuery
                .CountAsync(x => x.Status == "Issued");

            int returnedLoans = await loansQuery
                .CountAsync(x => x.ReturnDate != null);

            // Last six months activity
            var currentMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1);

            var monthlyStart = currentMonth.AddMonths(-5);

            var loanRecords = await loansQuery
                .Where(x =>
                    x.IssueDate >= monthlyStart ||
                    x.ReturnDate >= monthlyStart)
                .Select(x => new
                {
                    x.IssueDate,
                    x.ReturnDate
                })
                .ToListAsync();

            var monthlyActivity = new List<MonthlyLoanActivityViewModel>();

            for (int i = 0; i < 6; i++)
            {
                var monthDate = monthlyStart.AddMonths(i);

                int issuedCount = loanRecords.Count(x =>
                    x.IssueDate.Year == monthDate.Year &&
                    x.IssueDate.Month == monthDate.Month);

                int returnedCount = loanRecords.Count(x =>
                    x.ReturnDate.HasValue &&
                    x.ReturnDate.Value.Year == monthDate.Year &&
                    x.ReturnDate.Value.Month == monthDate.Month);

                monthlyActivity.Add(new MonthlyLoanActivityViewModel
                {
                    Month = monthDate.ToString("MMM yyyy"),
                    Issued = issuedCount,
                    Returned = returnedCount
                });
            }

            // Recent loan activity
            var recentLoans = await loansQuery
                .OrderByDescending(x => x.IssueDate)
                .Take(10)
                .Select(x => new RecentLoanActivityViewModel
                {
                    LoanId = x.LoanId,
                    StudentName = x.Student.StudentName,
                    BookTitle = x.Copy.Book.Title,
                    CopyCode = x.Copy.CopyCode,
                    IssueDate = x.IssueDate,
                    DueDate = x.DueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.ReturnDate != null
                        ? "Returned"
                        : x.DueDate < today
                            ? "Overdue"
                            : "Borrowed"
                })
                .ToListAsync();

            return new DashboardViewModel
            {
                TotalBooks = library.TotalBooks,
                TotalLibraries = 1,
                TotalCopies = totalCopies,
                CurrentlyBorrowed = borrowedCopies,
                AvailableCopies = availableCopies,
                MaintenanceCopies = maintenanceCopies,
                ReturnedBooks = returnedLoans,
                Libraries = new List<LibraryDashboardItemViewModel>
                {
                    library
                },
                MonthlyActivity = monthlyActivity,
                RecentLoans = recentLoans
            };
        }

        public async Task<DashboardViewModel> GetStudentDashboardAsync(int studentUserId)
        {
            var student = await _context.StudentProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == studentUserId);

            if (student == null)
            {
                throw new InvalidOperationException(
                    "Student profile was not found.");
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var activeLoans = _context.Loans
                .AsNoTracking()
                .Where(x =>
                    x.StudentId == student.StudentId &&
                    x.ReturnDate == null);

            var returnedLoans = _context.Loans
                .AsNoTracking()
                .Where(x =>
                    x.StudentId == student.StudentId &&
                    x.ReturnDate != null);

            int activeCount = await activeLoans.CountAsync();
            int returnedCount = await returnedLoans.CountAsync();
            int overdueCount = await activeLoans
                .CountAsync(x => x.DueDate < today);

            return new DashboardViewModel
            {
                CurrentlyBorrowed = activeCount,
                MyActiveLoans = activeCount,
                MyReturnedLoans = returnedCount,
                MyOverdueLoans = overdueCount
            };
        }

        private async Task<DashboardViewModel> BuildLibraryDashboardAsync(int? libraryId)
        {
            var librariesQuery =
                from library in _context.Libraries.AsNoTracking()
                where !libraryId.HasValue ||
                      library.LibraryId == libraryId.Value
                select new LibraryDashboardItemViewModel
                {
                    LibraryId = library.LibraryId,
                    LibraryName = library.LibraryName,
                    TotalBooks = library.BookCopies
                        .Select(x => x.BookId)
                        .Distinct()
                        .Count(),
                    TotalCopies = library.BookCopies.Count(),
                    BorrowedBooks = library.BookCopies.Count(x =>
                        x.Status == "Issued"),
                    ReturnedBooks = _context.Loans.Count(x =>
                        x.Copy.LibraryId == library.LibraryId &&
                        x.ReturnDate != null)
                };

            var libraries = await librariesQuery
                .OrderBy(x => x.LibraryName)
                .ToListAsync();

            int totalBooks;

            if (libraryId.HasValue)
            {
                totalBooks = libraries.Sum(x => x.TotalBooks);
            }
            else
            {
                totalBooks = await _context.Books
                    .AsNoTracking()
                    .CountAsync();
            }

            return new DashboardViewModel
            {
                TotalBooks = totalBooks,
                TotalLibraries = libraries.Count,
                TotalCopies = libraries.Sum(x => x.TotalCopies),
                CurrentlyBorrowed = libraries.Sum(x => x.BorrowedBooks),
                Libraries = libraries
            };
        }
    }
}
