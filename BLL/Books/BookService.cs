
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.Books
{
    public class BookService : IBookService
    {
        private readonly LmsDbContext _context;

        public BookService(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookListItemViewModel>> GetBooksAsync(
            string? search = null)
        {
            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            var query = _context.Books
                .AsNoTracking()
                .Where(b =>
                    search == null ||
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    (b.Isbn != null && b.Isbn.Contains(search)) ||
                    (b.Publisher != null && b.Publisher.Contains(search)))
                .OrderBy(b => b.Title)
                .Select(b => new BookListItemViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author,
                    Isbn = b.Isbn,
                    Publisher = b.Publisher,
                    CoverImagePath = b.CoverImagePath,
                    TotalCopies = b.BookCopies.Count(),
                    AvailableCopies = b.BookCopies.Count(
                        c => c.Status == "Available")
                });

            return await query.ToListAsync();
        }

        public async Task<BookDetailsViewModel?> GetBookDetailsAsync(
            int bookId)
        {
            var book = await _context.Books
                .AsNoTracking()
                .Include(b => b.BookCopies)
                    .ThenInclude(c => c.Library)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null)
                return null;

            var copies = book.BookCopies.ToList();

            var model = new BookDetailsViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Isbn = book.Isbn,
                Publisher = book.Publisher,
                Description = book.Description,
                CoverImagePath = book.CoverImagePath,

                TotalCopies = copies.Count,

                AvailableCopies = copies.Count(
                    c => c.Status == "Available"),

                IssuedCopies = copies.Count(
                    c => c.Status == "Issued"),

                MaintenanceCopies = copies.Count(
                    c => c.Status == "Maintenance"),

                LibraryAvailability = copies
                    .GroupBy(c => new
                    {
                        c.LibraryId,
                        LibraryName = c.Library != null
                            ? c.Library.LibraryName
                            : "Library"
                    })
                    .OrderBy(g => g.Key.LibraryName)
                    .Select(g => new LibraryBookCopySummaryViewModel
                    {
                        LibraryId = g.Key.LibraryId,
                        LibraryName = g.Key.LibraryName,

                        TotalCopies = g.Count(),

                        AvailableCopies = g.Count(
                            c => c.Status == "Available"),

                        IssuedCopies = g.Count(
                            c => c.Status == "Issued"),

                        MaintenanceCopies = g.Count(
                            c => c.Status == "Maintenance")
                    })
                    .ToList()
            };

            return model;
        }

        public async Task<int> CreateBookWithCopiesAsync(
            BookFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager)
        {
            if (model.TotalQuantity < 1 || model.TotalQuantity > 500)
                throw new InvalidOperationException(
                    "Quantity must be between 1 and 500.");

            int libraryId;

            if (isStaff)
            {
                libraryId = await GetStaffLibraryIdAsync(userId);
            }
            else if (isLibraryManager)
            {
                libraryId = await GetLibraryManagerLibraryIdAsync(userId);
            }
            else
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to create books.");
            }

            string? isbn = Normalize(model.Isbn);

            if (isbn != null)
            {
                bool isbnExists = await _context.Books
                    .AnyAsync(b => b.Isbn == isbn);

                if (isbnExists)
                    throw new InvalidOperationException(
                        "A book with this ISBN already exists.");
            }

            bool libraryExists = await _context.Libraries
                .AnyAsync(l => l.LibraryId == libraryId);

            if (!libraryExists)
                throw new InvalidOperationException(
                    "Assigned library was not found.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var book = new Book
                {
                    Title = model.Title.Trim(),
                    Author = model.Author.Trim(),
                    Isbn = isbn,
                    Publisher = Normalize(model.Publisher),
                    Description = Normalize(model.Description),
                    CoverImagePath = Normalize(model.CoverImagePath)
                };

                _context.Books.Add(book);

                await _context.SaveChangesAsync();

                for (int i = 1; i <= model.TotalQuantity; i++)
                {
                    string copyCode =
                        $"BK{book.BookId:D6}-L{libraryId:D4}-{i:D4}";

                    _context.BookCopies.Add(new BookCopy
                    {
                        BookId = book.BookId,
                        LibraryId = libraryId,
                        CopyCode = copyCode,
                        Status = "Available"
                    });
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return book.BookId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateBookAsync(
            int bookId,
            BookFormViewModel model)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null)
                return false;

            string? isbn = Normalize(model.Isbn);

            if (isbn != null)
            {
                bool duplicate = await _context.Books.AnyAsync(
                    b => b.Isbn == isbn && b.BookId != bookId);

                if (duplicate)
                    throw new InvalidOperationException(
                        "Another book already uses this ISBN.");
            }

            book.Title = model.Title.Trim();
            book.Author = model.Author.Trim();
            book.Isbn = isbn;
            book.Publisher = Normalize(model.Publisher);
            book.Description = Normalize(model.Description);
            book.CoverImagePath = Normalize(model.CoverImagePath);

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

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
