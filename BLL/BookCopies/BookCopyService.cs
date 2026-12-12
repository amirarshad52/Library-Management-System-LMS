using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.BookCopies
{
    public class BookCopyService
    {
        private readonly BookCopyQueries _queries;
        public BookCopyService(LmsDbContext context)
        {
            _queries = new BookCopyQueries(context);
        }

        public Task<BookCopyIndexViewModel> GetBookCopiesAsync(
            int userId,
            bool isStaff,
            bool isMainAdmin,
            bool isLibraryManager,
            string? search = null,
            string? status = null)
            => _queries.GetBookCopiesAsync(userId, isStaff, isMainAdmin, isLibraryManager, search, status);

        public Task<BookCopyFormViewModel> GetCreateFormAsync(
            int userId,
            bool isStaff,
            bool isLibraryManager)
            => _queries.GetCreateFormAsync(userId, isStaff, isLibraryManager);

        public Task<int> CreateBookCopyAsync(
            BookCopyFormViewModel model,
            int userId,
            bool isStaff,
            bool isLibraryManager)
            => _queries.CreateBookCopyAsync(model, userId, isStaff, isLibraryManager);

        public Task<bool> ChangeCopyStatusAsync(
            int copyId,
            string status,
            int userId,
            bool isStaff,
            bool isLibraryManager)
            => _queries.ChangeCopyStatusAsync(copyId, status, userId, isStaff, isLibraryManager);
    }
}
