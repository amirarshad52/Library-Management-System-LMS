
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.Books
{
    public class BookService
    {
        private readonly BookQueries _queries;
        public BookService(LmsDbContext context)
        {
            _queries = new BookQueries(context);
        }

        public Task<List<BookListItemViewModel>> GetBooksAsync(
            string? search = null)
            => _queries.GetBooksAsync(search);

        public Task<BookDetailsViewModel?> GetBookDetailsAsync(
            int bookId)
            => _queries.GetBookDetailsAsync(bookId);

        public Task<int> CreateBookWithCopiesAsync(
            BookFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager)
            => _queries.CreateBookWithCopiesAsync(model, userId, isStaff, isLibraryManager);

        public Task<bool> UpdateBookAsync(
            int bookId,
            BookFormViewModel model)
            => _queries.UpdateBookAsync(bookId, model);
    }
}
