
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.AdminManagement
{
    public class AdminManagementService
    {
        private readonly AdminManagementQueries _queries;
        public AdminManagementService(LmsDbContext context)
        {
            _queries = new AdminManagementQueries(context);
        }

        public Task<AdminManagementIndexViewModel> GetLibraryManagerManagementAsync()
            => _queries.GetLibraryManagerManagementAsync();

        public Task<LibraryManagementViewModel> GetLibrariesAsync()
            => _queries.GetLibrariesAsync();

        public Task CreateLibraryAsync(
            int performedByUserId,
            CreateLibraryViewModel model)
            => _queries.CreateLibraryAsync(performedByUserId, model);

        public Task CreateLibraryManagerAsync(
            int performedByUserId,
            CreateLibraryManagerViewModel model)
            => _queries.CreateLibraryManagerAsync(performedByUserId, model);

        public Task<bool> SetLibraryManagerStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive)
            => _queries.SetLibraryManagerStatusAsync(performedByUserId, targetUserId, isActive);

        public Task<bool> TransferLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
            => _queries.TransferLibraryManagerAsync(performedByUserId, targetUserId, newLibraryId, reason);
    }
}
