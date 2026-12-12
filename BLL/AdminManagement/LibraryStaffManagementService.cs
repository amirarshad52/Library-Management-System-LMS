
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.AdminManagement
{
    public class LibraryStaffManagementService
    {
        private readonly LibraryStaffManagementQueries _queries;
        public LibraryStaffManagementService(LmsDbContext db)
        {
            _queries = new LibraryStaffManagementQueries(db);
        }

        public Task<StaffManagementViewModel> GetLibraryStaffAsync(
            int managerUserId)
            => _queries.GetLibraryStaffAsync(managerUserId);

        public Task<bool> SetLibraryStaffStatusAsync(
            int managerUserId,
            int targetUserId,
            bool isActive)
            => _queries.SetLibraryStaffStatusAsync(managerUserId, targetUserId, isActive);
    }
}
