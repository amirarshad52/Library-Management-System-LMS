using Model.ViewModels;

namespace BLL.BookCopies
{
    public interface IBookCopyService
    {
        Task<BookCopyIndexViewModel> GetBookCopiesAsync(
            int userId,
            bool isStaff,
            bool isMainAdmin,
            bool isLibraryManager,
            string? search = null,
            string? status = null);

        Task<BookCopyFormViewModel> GetCreateFormAsync(
            int userId,
            bool isStaff,
            bool isLibraryManager);

        Task<int> CreateBookCopyAsync(
            BookCopyFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager);

        Task<bool> ChangeCopyStatusAsync(
            int copyId,
            string status,
            int userId,
            bool isStaff,
            bool isLibraryManager);
    }
}