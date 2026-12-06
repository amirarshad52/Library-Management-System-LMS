
using Model.ViewModels;

namespace BLL.AccountProfile
{
    public interface IAccountProfileService
    {
        Task<AdminProfileViewModel?> GetAdminProfileAsync(int userId);

        Task<AdminProfileViewModel?> GetRoleProfileAsync(
            int userId,
            string role);
    }
}
