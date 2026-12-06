using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.AccountProfile
{
    public class AccountProfileService : IAccountProfileService
    {
        private readonly LmsDbContext _context;

        public AccountProfileService(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<AdminProfileViewModel?> GetAdminProfileAsync(
            int userId)
        {
            var profileQuery =
                from account in _context.UserAccounts.AsNoTracking()
                where account.UserId == userId
                    && account.Role == "Admin"
                    && account.IsMainAdmin
                select new AdminProfileViewModel
                {
                    UserId = account.UserId,
                    FullName = account.FullName,
                    Email = account.Email,
                    Role = account.Role,
                    CreatedAt = account.CreatedAt,
                    IsActive = account.IsActive,
                    IsGoogleLinked =
                        !string.IsNullOrWhiteSpace(account.GoogleSubject)
                };

            return await profileQuery.FirstOrDefaultAsync();
        }

        public async Task<AdminProfileViewModel?> GetRoleProfileAsync(
            int userId,
            string role)
        {
            var profileQuery =
                from account in _context.UserAccounts.AsNoTracking()
                where account.UserId == userId
                    && account.Role == role
                select new AdminProfileViewModel
                {
                    UserId = account.UserId,
                    FullName = account.FullName,
                    Email = account.Email,
                    Role = account.Role,
                    CreatedAt = account.CreatedAt,
                    IsActive = account.IsActive,
                    IsGoogleLinked =
                        !string.IsNullOrWhiteSpace(account.GoogleSubject)
                };

            return await profileQuery.FirstOrDefaultAsync();
        }
    }
}