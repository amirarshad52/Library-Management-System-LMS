using Model.ViewModels;

namespace BLL.Books
{
    public interface IBookService
    {
        Task<List<BookListItemViewModel>> GetBooksAsync(
            string? search = null);

        Task<BookDetailsViewModel?> GetBookDetailsAsync(
            int bookId);

        Task<int> CreateBookWithCopiesAsync(
            BookFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager);

        Task<bool> UpdateBookAsync(
            int bookId,
            BookFormViewModel model);
    }
}