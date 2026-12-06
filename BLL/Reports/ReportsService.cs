using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.Reports
{
    public class ReportsService : IReportsService
    {
        private readonly LmsDbContext _db;

        public ReportsService(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<ReportsViewModel> GetSystemReportsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var sixMonthsAgo = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1).AddMonths(-5);

            var totalBooks = await _db.Books.CountAsync();

            var totalCopies = await _db.BookCopies.CountAsync();

            var maintenanceCopies = await _db.BookCopies
                .CountAsync(copy => copy.Status == "Maintenance");

            var totalIssued = await _db.Loans.CountAsync();

            var totalReturned = await _db.Loans
                .CountAsync(loan => loan.ReturnDate != null);

            var currentlyBorrowed = await _db.Loans
                .CountAsync(loan => loan.ReturnDate == null);

            var overdueBooks = await _db.Loans
                .CountAsync(loan =>
                    loan.ReturnDate == null &&
                    loan.DueDate < today);

            // Monthly issue statistics
            var monthlyIssued = await (
                from loan in _db.Loans.AsNoTracking()
                where loan.IssueDate >= sixMonthsAgo
                group loan by new
                {
                    loan.IssueDate.Year,
                    loan.IssueDate.Month
                }
                into grouped
                select new
                {
                    grouped.Key.Year,
                    grouped.Key.Month,
                    Count = grouped.Count()
                }
            ).ToListAsync();

            // Monthly return statistics
            var monthlyReturned = await (
                from loan in _db.Loans.AsNoTracking()
                where loan.ReturnDate.HasValue
                let returnedAt = loan.ReturnDate.Value
                where returnedAt >= sixMonthsAgo
                group loan by new
                {
                    Year = returnedAt.Year,
                    Month = returnedAt.Month
                }
                into grouped
                select new
                {
                    grouped.Key.Year,
                    grouped.Key.Month,
                    Count = grouped.Count()
                }
            ).ToListAsync();

            var monthlyLoans = new List<MonthlyLoanReportViewModel>();

            for (int i = 0; i < 6; i++)
            {
                var monthDate = sixMonthsAgo.AddMonths(i);

                var issued = monthlyIssued
                    .Where(x =>
                        x.Year == monthDate.Year &&
                        x.Month == monthDate.Month)
                    .Select(x => x.Count)
                    .FirstOrDefault();

                var returned = monthlyReturned
                    .Where(x =>
                        x.Year == monthDate.Year &&
                        x.Month == monthDate.Month)
                    .Select(x => x.Count)
                    .FirstOrDefault();

                monthlyLoans.Add(new MonthlyLoanReportViewModel
                {
                    Month = monthDate.ToString("MMM yyyy"),
                    Issued = issued,
                    Returned = returned
                });
            }

            // Library-wise copy distribution
            var libraries = await (
                from library in _db.Libraries.AsNoTracking()
                select new LibraryReportViewModel
                {
                    LibraryName = library.LibraryName,

                    TotalCopies = _db.BookCopies.Count(
                        copy => copy.LibraryId == library.LibraryId),

                    Borrowed = _db.Loans.Count(
                        loan =>
                            loan.Copy.LibraryId == library.LibraryId &&
                            loan.ReturnDate == null),

                    Available = _db.BookCopies.Count(
                        copy =>
                            copy.LibraryId == library.LibraryId &&
                            copy.Status == "Available")
                }
                into result
                orderby result.LibraryName
                select result
            ).ToListAsync();

            // Most borrowed books
            var topBooks = await (
                from loan in _db.Loans.AsNoTracking()
                group loan by new
                {
                    loan.Copy.Book.BookId,
                    loan.Copy.Book.Title
                }
                into grouped
                orderby grouped.Count() descending
                select new TopBookReportViewModel
                {
                    Title = grouped.Key.Title,
                    BorrowCount = grouped.Count()
                }
            )
            .Take(5)
            .ToListAsync();

            // Overdue loans
            var overdueLoans = await (
                from loan in _db.Loans.AsNoTracking()
                join student in _db.StudentProfiles.AsNoTracking()
                    on loan.StudentId equals student.StudentId
                where loan.ReturnDate == null &&
                      loan.DueDate < today
                orderby loan.DueDate
                select new OverdueLoanReportViewModel
                {
                    LoanId = loan.LoanId,
                    StudentName = student.StudentName,
                    BookTitle = loan.Copy.Book.Title,
                    LibraryName = loan.Copy.Library.LibraryName,
                    DueDate = loan.DueDate,
                    DaysOverdue =
                        today.DayNumber - loan.DueDate.DayNumber
                }
            )
            .Take(20)
            .ToListAsync();

            // Recent loan transactions
            var recentLoans = await (
                from loan in _db.Loans.AsNoTracking()
                join student in _db.StudentProfiles.AsNoTracking()
                    on loan.StudentId equals student.StudentId
                orderby loan.IssueDate descending
                select new RecentLoanReportViewModel
                {
                    LoanId = loan.LoanId,
                    StudentName = student.StudentName,
                    BookTitle = loan.Copy.Book.Title,
                    LibraryName = loan.Copy.Library.LibraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.ReturnDate == null
                        ? (loan.DueDate < today ? "Overdue" : "Borrowed")
                        : "Returned"
                }
            )
            .Take(10)
            .ToListAsync();

            return new ReportsViewModel
            {
                TotalBooks = totalBooks,
                TotalCopies = totalCopies,
                TotalIssued = totalIssued,
                TotalReturned = totalReturned,
                CurrentlyBorrowed = currentlyBorrowed,
                OverdueBooks = overdueBooks,
                MaintenanceCopies = maintenanceCopies,
                MonthlyLoans = monthlyLoans,
                Libraries = libraries,
                TopBooks = topBooks,
                OverdueLoans = overdueLoans,
                RecentLoans = recentLoans
            };
        }

        public async Task<ReportsViewModel> GetLibraryReportsAsync(
            int managerUserId)
        {
            // Find manager's assigned library
            var libraryId = await (
                from profile in _db.AdminProfiles.AsNoTracking()
                where profile.UserId == managerUserId &&
                      profile.LibraryId != null
                select profile.LibraryId
            ).SingleOrDefaultAsync();

            if (!libraryId.HasValue)
                throw new UnauthorizedAccessException();

            int id = libraryId.Value;

            var today = DateOnly.FromDateTime(DateTime.Today);

            var sixMonthsAgo = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1).AddMonths(-5);

            // Library-specific loans
            var loansQuery = _db.Loans
                .AsNoTracking()
                .Where(loan => loan.Copy.LibraryId == id);

            // Monthly issued statistics
            var issuedGroups = await (
                from loan in loansQuery
                where loan.IssueDate >= sixMonthsAgo
                group loan by new
                {
                    loan.IssueDate.Year,
                    loan.IssueDate.Month
                }
                into grouped
                select new
                {
                    grouped.Key.Year,
                    grouped.Key.Month,
                    Count = grouped.Count()
                }
            ).ToListAsync();

            // Monthly returned statistics
            var returnedGroups = await (
                from loan in loansQuery
                where loan.ReturnDate.HasValue
                let returnedAt = loan.ReturnDate.Value
                where returnedAt >= sixMonthsAgo
                group loan by new
                {
                    Year = returnedAt.Year,
                    Month = returnedAt.Month
                }
                into grouped
                select new
                {
                    grouped.Key.Year,
                    grouped.Key.Month,
                    Count = grouped.Count()
                }
            ).ToListAsync();

            // Prepare monthly report
            var monthly = new List<MonthlyLoanReportViewModel>();

            for (int i = 0; i < 6; i++)
            {
                var monthDate = sixMonthsAgo.AddMonths(i);

                var issued = issuedGroups
                    .Where(x =>
                        x.Year == monthDate.Year &&
                        x.Month == monthDate.Month)
                    .Select(x => x.Count)
                    .FirstOrDefault();

                var returned = returnedGroups
                    .Where(x =>
                        x.Year == monthDate.Year &&
                        x.Month == monthDate.Month)
                    .Select(x => x.Count)
                    .FirstOrDefault();

                monthly.Add(new MonthlyLoanReportViewModel
                {
                    Month = monthDate.ToString("MMM yyyy"),
                    Issued = issued,
                    Returned = returned
                });
            }

            // Total distinct books in this library
            var totalBooks = await _db.BookCopies
                .Where(copy => copy.LibraryId == id)
                .Select(copy => copy.BookId)
                .Distinct()
                .CountAsync();

            // Total copies
            var totalCopies = await _db.BookCopies
                .CountAsync(copy => copy.LibraryId == id);

            // Maintenance copies
            var maintenanceCopies = await _db.BookCopies
                .CountAsync(copy =>
                    copy.LibraryId == id &&
                    copy.Status == "Maintenance");

            // Loan statistics
            var totalIssued = await loansQuery.CountAsync();

            var totalReturned = await loansQuery
                .CountAsync(loan => loan.ReturnDate != null);

            var active = await loansQuery
                .CountAsync(loan => loan.ReturnDate == null);

            // Available copies
            var availableCopies = await _db.BookCopies
                .CountAsync(copy =>
                    copy.LibraryId == id &&
                    copy.Status == "Available");

            // Overdue loans
            var overdue = await loansQuery
                .CountAsync(loan =>
                    loan.ReturnDate == null &&
                    loan.DueDate < today);

            // Library name
            var libraryName = await _db.Libraries
                .AsNoTracking()
                .Where(library => library.LibraryId == id)
                .Select(library => library.LibraryName)
                .SingleAsync();

            // Most borrowed books
            var topBooks = await (
                from loan in loansQuery
                group loan by loan.Copy.Book.Title
                into grouped
                orderby grouped.Count() descending
                select new TopBookReportViewModel
                {
                    Title = grouped.Key,
                    BorrowCount = grouped.Count()
                }
            )
            .Take(5)
            .ToListAsync();

            // Overdue loans with student information
            var overdueRows = await (
                from loan in loansQuery
                join student in _db.StudentProfiles.AsNoTracking()
                    on loan.StudentId equals student.StudentId
                where loan.ReturnDate == null &&
                      loan.DueDate < today
                orderby loan.DueDate
                select new OverdueLoanReportViewModel
                {
                    LoanId = loan.LoanId,
                    StudentName = student.StudentName,
                    BookTitle = loan.Copy.Book.Title,
                    LibraryName = libraryName,
                    DueDate = loan.DueDate,
                    DaysOverdue =
                        today.DayNumber - loan.DueDate.DayNumber
                }
            )
            .Take(50)
            .ToListAsync();

            // Recent loan transactions
            var recent = await (
                from loan in loansQuery
                join student in _db.StudentProfiles.AsNoTracking()
                    on loan.StudentId equals student.StudentId
                orderby loan.IssueDate descending
                select new RecentLoanReportViewModel
                {
                    LoanId = loan.LoanId,
                    StudentName = student.StudentName,
                    BookTitle = loan.Copy.Book.Title,
                    LibraryName = libraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.ReturnDate == null
                        ? (loan.DueDate < today ? "Overdue" : "Borrowed")
                        : "Returned"
                }
            )
            .Take(30)
            .ToListAsync();

            return new ReportsViewModel
            {
                TotalBooks = totalBooks,
                TotalCopies = totalCopies,
                TotalIssued = totalIssued,
                TotalReturned = totalReturned,
                CurrentlyBorrowed = active,
                OverdueBooks = overdue,
                MaintenanceCopies = maintenanceCopies,
                MonthlyLoans = monthly,

                Libraries = new List<LibraryReportViewModel>
                {
                    new LibraryReportViewModel
                    {
                        LibraryName = libraryName,
                        TotalCopies = totalCopies,
                        Borrowed = active,
                        Available = availableCopies
                    }
                },

                TopBooks = topBooks,
                OverdueLoans = overdueRows,
                RecentLoans = recent
            };
        }
    }
}