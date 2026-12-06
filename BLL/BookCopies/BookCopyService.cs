using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.BookCopies
{
    public class BookCopyService : IBookCopyService
    {
        private readonly LmsDbContext _context;

        public BookCopyService(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<BookCopyIndexViewModel> GetBookCopiesAsync(
            int userId,
            bool isStaff,
            bool isMainAdmin,
            bool isLibraryManager,
            string? search = null,
            string? status = null)
        {
            if (!isStaff && !isLibraryManager)
                throw new UnauthorizedAccessException();

            int libraryId = isStaff
                ? await GetStaffLibraryIdAsync(userId)
                : await GetLibraryManagerLibraryIdAsync(userId);

            var query = _context.BookCopies
                .AsNoTracking()
                .Where(c => c.LibraryId == libraryId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(c =>
                    c.Book.Title.Contains(search) ||
                    c.Book.Author.Contains(search) ||
                    c.CopyCode.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            var copies = await query
                .OrderBy(c => c.Book.Title)
                .ThenBy(c => c.CopyCode)
                .Select(c => new BookCopyListItemViewModel
                {
                    CopyId = c.CopyId,
                    BookId = c.BookId,
                    BookTitle = c.Book.Title,
                    LibraryId = c.LibraryId,
                    LibraryName = c.Library.LibraryName,
                    CopyCode = c.CopyCode,
                    Status = c.Status,
                    HasActiveLoan = c.Loan != null &&
                                    c.Loan.ReturnDate == null
                })
                .ToListAsync();

            string? libraryName = await _context.Libraries
                .Where(l => l.LibraryId == libraryId)
                .Select(l => l.LibraryName)
                .FirstOrDefaultAsync();

            return new BookCopyIndexViewModel
            {
                IsMainAdmin = false,
                AssignedLibraryName = libraryName,
                TotalCopies = copies.Count,
                Search = search,
                StatusFilter = status,
                BookCopies = copies
            };
        }

        public async Task<BookCopyFormViewModel> GetCreateFormAsync(
            int userId,
            bool isStaff,
            bool isLibraryManager)
        {
            if (!isStaff && !isLibraryManager)
                throw new UnauthorizedAccessException();

            int libraryId = isStaff
                ? await GetStaffLibraryIdAsync(userId)
                : await GetLibraryManagerLibraryIdAsync(userId);

            var books = await _context.Books
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .Select(b => new BookOptionViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author
                })
                .ToListAsync();

            var library = await _context.Libraries
                .AsNoTracking()
                .Where(l => l.LibraryId == libraryId)
                .Select(l => new LibraryOptionViewModel
                {
                    LibraryId = l.LibraryId,
                    LibraryName = l.LibraryName
                })
                .FirstOrDefaultAsync();

            var model = new BookCopyFormViewModel
            {
                IsStaff = isStaff,
                LibraryId = libraryId,
                Status = "Available",
                Books = books
            };

            if (library != null)
                model.Libraries.Add(library);

            return model;
        }

        public async Task<int> CreateBookCopyAsync(
            BookCopyFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager)
        {
            if (!isStaff && !isLibraryManager)
                throw new UnauthorizedAccessException();

            int libraryId = isStaff
                ? await GetStaffLibraryIdAsync(userId)
                : await GetLibraryManagerLibraryIdAsync(userId);

            string copyCode = model.CopyCode.Trim();

            if (string.IsNullOrWhiteSpace(copyCode))
                throw new InvalidOperationException(
                    "Copy code is required.");

            if (model.Status != "Available" &&
                model.Status != "Maintenance")
                throw new InvalidOperationException(
                    "Only Available or Maintenance status can be selected.");

            bool bookExists = await _context.Books
                .AnyAsync(b => b.BookId == model.BookId);

            if (!bookExists)
                throw new InvalidOperationException(
                    "Selected book does not exist.");

            bool duplicate = await _context.BookCopies
                .AnyAsync(c => c.CopyCode == copyCode);

            if (duplicate)
                throw new InvalidOperationException(
                    "This copy code is already in use.");

            var copy = new BookCopy
            {
                BookId = model.BookId,
                LibraryId = libraryId,
                CopyCode = copyCode,
                Status = model.Status
            };

            _context.BookCopies.Add(copy);

            await _context.SaveChangesAsync();

            return copy.CopyId;
        }

        public async Task<bool> ChangeCopyStatusAsync(
            int copyId,
            string status,
            int userId,
            bool isStaff,
            bool isLibraryManager)
        {
            if (!isStaff && !isLibraryManager)
                throw new UnauthorizedAccessException();

            if (status != "Available" && status != "Maintenance")
                throw new InvalidOperationException(
                    "Only Available or Maintenance status can be selected.");

            int libraryId = isStaff
                ? await GetStaffLibraryIdAsync(userId)
                : await GetLibraryManagerLibraryIdAsync(userId);

            var copy = await _context.BookCopies
                .Include(c => c.Loan)
                .FirstOrDefaultAsync(c =>
                    c.CopyId == copyId &&
                    c.LibraryId == libraryId);

            if (copy == null)
                return false;

            if (copy.Loan != null && copy.Loan.ReturnDate == null)
                throw new InvalidOperationException(
                    "An issued copy cannot have its status changed.");

            copy.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<int> GetStaffLibraryIdAsync(int userId)
        {
            int? libraryId = await _context.StaffProfiles
                .Where(s => s.UserId == userId)
                .Select(s => (int?)s.LibraryId)
                .FirstOrDefaultAsync();

            if (!libraryId.HasValue || libraryId.Value <= 0)
                throw new UnauthorizedAccessException(
                    "No library is assigned to this Staff account.");

            return libraryId.Value;
        }

        private async Task<int> GetLibraryManagerLibraryIdAsync(int userId)
        {
            int? libraryId = await (
                from profile in _context.AdminProfiles
                join account in _context.UserAccounts
                    on profile.UserId equals account.UserId
                where profile.UserId == userId &&
                      account.Role == "LibraryManager"
                select (int?)profile.LibraryId
            ).FirstOrDefaultAsync();

            if (!libraryId.HasValue || libraryId.Value <= 0)
                throw new UnauthorizedAccessException(
                    "No library is assigned to this Library Manager.");

            return libraryId.Value;
        }
    }
}