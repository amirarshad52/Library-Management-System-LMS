using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.Loans
{
    public class LoanService : ILoanService
    {
        private readonly LmsDbContext _db;

        public LoanService(LmsDbContext db)
        {
            _db = db;
        }

        // Resolve the library assigned to the logged-in user.
        private async Task<int> GetLibraryId(int userId, bool isStaff)
        {
            if (isStaff)
            {
                var staffLibraryQuery =
                    from profile in _db.StaffProfiles.AsNoTracking()
                    where profile.UserId == userId
                    select (int?)profile.LibraryId;

                var libraryId = await staffLibraryQuery.SingleOrDefaultAsync();

                if (libraryId == null || libraryId <= 0)
                {
                    throw new UnauthorizedAccessException(
                        "No library is assigned to this staff account.");
                }

                return libraryId.Value;
            }

            var managerLibraryQuery =
                from profile in _db.AdminProfiles.AsNoTracking()
                join account in _db.UserAccounts.AsNoTracking()
                    on profile.UserId equals account.UserId
                where profile.UserId == userId
                      && account.Role == "LibraryManager"
                select (int?)profile.LibraryId;

            var managerLibraryId =
                await managerLibraryQuery.SingleOrDefaultAsync();

            if (managerLibraryId == null || managerLibraryId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "No library is assigned to this Library Manager account.");
            }

            return managerLibraryId.Value;
        }

        private async Task<string> GetLibraryName(int libraryId)
        {
            var name = await _db.Libraries
                .AsNoTracking()
                .Where(x => x.LibraryId == libraryId)
                .Select(x => x.LibraryName)
                .SingleOrDefaultAsync();

            return name ?? "";
        }

        // Existing loan overview.
        public async Task<LoanIndexViewModel> GetLoansAsync(
            int userId,
            bool isStaff)
        {
            int libraryId = await GetLibraryId(userId, isStaff);

            var loansQuery =
                from loan in _db.Loans.AsNoTracking()
                where loan.Copy.LibraryId == libraryId
                select new LoanListItemViewModel
                {
                    LoanId = loan.LoanId,
                    CopyId = loan.CopyId,
                    CopyCode = loan.Copy.CopyCode,
                    BookTitle = loan.Copy.Book.Title,
                    StudentName = loan.Student.StudentName,
                    StudentEmail = loan.Student.UniversityEmail,
                    LibraryName = loan.Copy.Library.LibraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.ReturnDate != null
                        ? "Returned"
                        : loan.DueDate < DateOnly.FromDateTime(DateTime.Today)
                            ? "Overdue"
                            : "Issued"
                };

            var activeQuery =
                from loan in loansQuery
                where loan.ReturnDate == null
                orderby loan.DueDate
                select loan;

            var returnedQuery =
                from loan in loansQuery
                where loan.ReturnDate != null
                orderby loan.ReturnDate descending
                select loan;

            return new LoanIndexViewModel
            {
                ActiveLoans = await activeQuery.ToListAsync(),
                ReturnedLoans = await returnedQuery.Take(100).ToListAsync()
            };
        }

        // Load Issue Book page.
        public async Task<IssueBookPageViewModel> GetIssuePageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId)
        {
            int libraryId = await GetLibraryId(userId, isStaff);

            var model = new IssueBookPageViewModel
            {
                LibraryName = await GetLibraryName(libraryId),
                Search = search,
                IssueForm = new IssueLoanViewModel
                {
                    StudentId = studentId ?? 0,
                    DueDate = DateOnly.FromDateTime(
                        DateTime.Today.AddDays(14))
                }
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                model.Students = await FindStudentsAsync(search);
            }

            if (studentId.HasValue && studentId.Value > 0)
            {
                model.SelectedStudent = await GetStudentAsync(studentId.Value);

                if (model.SelectedStudent != null)
                {
                    model.ActiveLoans = await GetStudentActiveLoansAsync(
                        studentId.Value);

                    model.ActiveLoanCount = await _db.Loans
                        .CountAsync(x =>
                            x.StudentId == studentId.Value &&
                            x.ReturnDate == null);

                    model.HasOverdueLoan = await _db.Loans
                        .AnyAsync(x =>
                            x.StudentId == studentId.Value &&
                            x.ReturnDate == null &&
                            x.DueDate <
                            DateOnly.FromDateTime(DateTime.Today));

                    model.AvailableCopies =
                        await GetAvailableCopiesAsync(libraryId);

                    model.CanIssue =
                        !model.HasOverdueLoan &&
                        model.ActiveLoanCount < 5 &&
                        model.AvailableCopies.Count > 0;
                }
            }

            return model;
        }

        // Search students by name, email or Student ID.
        private async Task<List<StudentSearchResultViewModel>> FindStudentsAsync(
            string search)
        {
            search = search.Trim();

            int.TryParse(search, out int studentId);

            var query =
                from student in _db.StudentProfiles.AsNoTracking()
                where student.StudentName.Contains(search)
                      || student.UniversityEmail.Contains(search)
                      || (studentId > 0 && student.StudentId == studentId)
                orderby student.StudentName
                select new StudentSearchResultViewModel
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    UniversityEmail = student.UniversityEmail
                };

            return await query.Take(100).ToListAsync();
        }

        private async Task<StudentSearchResultViewModel?> GetStudentAsync(
            int studentId)
        {
            var query =
                from student in _db.StudentProfiles.AsNoTracking()
                where student.StudentId == studentId
                select new StudentSearchResultViewModel
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    UniversityEmail = student.UniversityEmail
                };

            return await query.SingleOrDefaultAsync();
        }

        private async Task<List<LoanListItemViewModel>>
            GetStudentActiveLoansAsync(int studentId)
        {
            var query =
                from loan in _db.Loans.AsNoTracking()
                where loan.StudentId == studentId
                      && loan.ReturnDate == null
                orderby loan.DueDate
                select new LoanListItemViewModel
                {
                    LoanId = loan.LoanId,
                    CopyId = loan.CopyId,
                    CopyCode = loan.Copy.CopyCode,
                    BookTitle = loan.Copy.Book.Title,
                    StudentName = loan.Student.StudentName,
                    StudentEmail = loan.Student.UniversityEmail,
                    LibraryName = loan.Copy.Library.LibraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.DueDate <
                        DateOnly.FromDateTime(DateTime.Today)
                            ? "Overdue"
                            : "Issued"
                };

            return await query.ToListAsync();
        }

        private async Task<List<AvailableCopyOptionViewModel>>
            GetAvailableCopiesAsync(int libraryId)
        {
            var query =
                from copy in _db.BookCopies.AsNoTracking()
                where copy.LibraryId == libraryId
                      && copy.Status == "Available"
                      && !_db.Loans.Any(loan =>
                          loan.CopyId == copy.CopyId &&
                          loan.ReturnDate == null)
                orderby copy.Book.Title, copy.CopyCode
                select new AvailableCopyOptionViewModel
                {
                    CopyId = copy.CopyId,
                    CopyCode = copy.CopyCode,
                    BookTitle = copy.Book.Title,
                    Author = copy.Book.Author
                };

            return await query.ToListAsync();
        }

        // Create a provisional student before their first Google login.
        public async Task<int> CreateProvisionalStudentAsync(
            int userId,
            bool isStaff,
            string fullName,
            string universityEmail)
        {
            await GetLibraryId(userId, isStaff);

            fullName = (fullName ?? "").Trim();
            universityEmail = (universityEmail ?? "").Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 150)
            {
                throw new InvalidOperationException(
                    "Please enter a valid student name.");
            }

            if (!IsUolEmail(universityEmail))
            {
                throw new InvalidOperationException(
                    "Only UOL email addresses are allowed for students.");
            }

            bool emailExists = await _db.StudentProfiles
                .AnyAsync(x => x.UniversityEmail == universityEmail);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "A student profile with this email already exists.");
            }

            bool accountExists = await _db.UserAccounts
                .AnyAsync(x => x.Email == universityEmail);

            if (accountExists)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            var student = new StudentProfile
            {
                StudentName = fullName,
                UniversityEmail = universityEmail,
                UserId = null
            };

            _db.StudentProfiles.Add(student);

            await _db.SaveChangesAsync();

            return student.StudentId;
        }

        private static bool IsUolEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int at = email.LastIndexOf('@');

            if (at < 0 || at == email.Length - 1)
                return false;

            string domain = email[(at + 1)..].ToLowerInvariant();

            return domain == "uol.edu.pk"
                   || domain.EndsWith(".uol.edu.pk");
        }

        // Issue a selected book copy to a selected student.
        public async Task IssueAsync(
            int userId,
            bool isStaff,
            IssueLoanViewModel model)
        {
            int libraryId = await GetLibraryId(userId, isStaff);

            if (model.StudentId <= 0)
            {
                throw new InvalidOperationException(
                    "Please select a student.");
            }

            if (model.CopyId <= 0)
            {
                throw new InvalidOperationException(
                    "Please select an available book copy.");
            }

            var student = await _db.StudentProfiles
                .SingleOrDefaultAsync(x => x.StudentId == model.StudentId);

            if (student == null)
            {
                throw new InvalidOperationException(
                    "The selected student does not exist.");
            }

            // Maximum five active loans across all libraries.
            int activeLoans = await _db.Loans.CountAsync(x =>
                x.StudentId == student.StudentId &&
                x.ReturnDate == null);

            if (activeLoans >= 5)
            {
                throw new InvalidOperationException(
                    "This student already has the maximum of 5 active loans.");
            }

            // Any overdue active loan blocks a new issue.
            bool hasOverdueLoan = await _db.Loans.AnyAsync(x =>
                x.StudentId == student.StudentId &&
                x.ReturnDate == null &&
                x.DueDate < DateOnly.FromDateTime(DateTime.Today));

            if (hasOverdueLoan)
            {
                throw new InvalidOperationException(
                    "This student has an overdue book. Return the overdue book before issuing another one.");
            }

            var copy = await _db.BookCopies
                .Include(x => x.Book)
                .SingleOrDefaultAsync(x =>
                    x.CopyId == model.CopyId &&
                    x.LibraryId == libraryId);

            if (copy == null)
            {
                throw new InvalidOperationException(
                    "The selected copy does not belong to your assigned library.");
            }

            bool copyHasActiveLoan = await _db.Loans.AnyAsync(x =>
                x.CopyId == copy.CopyId &&
                x.ReturnDate == null);

            if (copy.Status != "Available" || copyHasActiveLoan)
            {
                throw new InvalidOperationException(
                    "This book copy is no longer available.");
            }

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            if (model.DueDate < today)
            {
                throw new InvalidOperationException(
                    "Due date cannot be in the past.");
            }

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var loan = new Loan
            {
                StudentId = student.StudentId,
                CopyId = copy.CopyId,
                IssueDate = DateTime.UtcNow,
                DueDate = model.DueDate
            };

            if (isStaff)
            {
                loan.IssuedByStaffId = await _db.StaffProfiles
                    .Where(x => x.UserId == userId)
                    .Select(x => (int?)x.StaffId)
                    .SingleAsync();
            }
            else
            {
                loan.IssuedByUserId = userId;
            }

            copy.Status = "Issued";

            _db.Loans.Add(loan);

            await _db.SaveChangesAsync();

            _db.EmailNotifications.Add(new EmailNotification
            {
                LoanId = loan.LoanId,
                RecipientEmail = student.UniversityEmail,
                NotificationType = "BookIssued",
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        // Load Return Book page.
        public async Task<ReturnBookPageViewModel> GetReturnPageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId)
        {
            int libraryId = await GetLibraryId(userId, isStaff);

            var model = new ReturnBookPageViewModel
            {
                LibraryName = await GetLibraryName(libraryId),
                Search = search
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();

                // First check whether the search is a Copy Code.
                var copyLoanQuery =
                    from loan in _db.Loans.AsNoTracking()
                    where loan.Copy.LibraryId == libraryId
                          && loan.Copy.CopyCode == term
                          && loan.ReturnDate == null
                    select loan.StudentId;

                int? copyStudentId =
                    await copyLoanQuery.Select(x => (int?)x)
                        .SingleOrDefaultAsync();

                if (copyStudentId.HasValue)
                {
                    studentId = copyStudentId.Value;
                }
                else
                {
                    model.Students = await FindStudentsAsync(term);
                }
            }

            if (studentId.HasValue && studentId.Value > 0)
            {
                model.SelectedStudent = await GetStudentAsync(studentId.Value);

                if (model.SelectedStudent != null)
                {
                    // Only show active loans from the logged-in user's library.
                    var activeLoansQuery =
                        from loan in _db.Loans.AsNoTracking()
                        where loan.StudentId == studentId.Value
                              && loan.Copy.LibraryId == libraryId
                              && loan.ReturnDate == null
                        orderby loan.DueDate
                        select new LoanListItemViewModel
                        {
                            LoanId = loan.LoanId,
                            CopyId = loan.CopyId,
                            CopyCode = loan.Copy.CopyCode,
                            BookTitle = loan.Copy.Book.Title,
                            StudentName = loan.Student.StudentName,
                            StudentEmail = loan.Student.UniversityEmail,
                            LibraryName = loan.Copy.Library.LibraryName,
                            IssueDate = loan.IssueDate,
                            DueDate = loan.DueDate,
                            ReturnDate = loan.ReturnDate,
                            Status = loan.DueDate <
                                DateOnly.FromDateTime(DateTime.Today)
                                    ? "Overdue"
                                    : "Issued"
                        };

                    model.ActiveLoans =
                        await activeLoansQuery.ToListAsync();
                }
            }

            return model;
        }

        // Return an active loan from the user's assigned library.
        public async Task<bool> ReturnAsync(
            int userId,
            bool isStaff,
            int loanId)
        {
            int libraryId = await GetLibraryId(userId, isStaff);

            var loan = await _db.Loans
                .Include(x => x.Copy)
                .Include(x => x.Student)
                .SingleOrDefaultAsync(x =>
                    x.LoanId == loanId &&
                    x.Copy.LibraryId == libraryId &&
                    x.ReturnDate == null);

            if (loan == null)
                return false;

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            loan.ReturnDate = DateTime.UtcNow;
            loan.Copy.Status = "Available";

            if (isStaff)
            {
                loan.ReturnedByStaffId = await _db.StaffProfiles
                    .Where(x => x.UserId == userId)
                    .Select(x => (int?)x.StaffId)
                    .SingleAsync();
            }
            else
            {
                loan.ReturnedByUserId = userId;
            }

            _db.EmailNotifications.Add(new EmailNotification
            {
                LoanId = loan.LoanId,
                RecipientEmail = loan.Student.UniversityEmail,
                NotificationType = "BookReturned",
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
    }
}