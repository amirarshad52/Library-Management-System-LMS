using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.AccountProfile
{
    public class AccountProfileService
    {
        private readonly AccountProfileQueries _queries;
        public AccountProfileService(LmsDbContext context)
        {
            _queries = new AccountProfileQueries(context);
        }

        public Task<AdminProfileViewModel?> GetAdminProfileAsync(
            int userId)
            => _queries.GetAdminProfileAsync(userId);

        public Task<AdminProfileViewModel?> GetRoleProfileAsync(
            int userId,
            string role)
            => _queries.GetRoleProfileAsync(userId, role);
    }
}
