
using System.Security.Claims;

namespace BLL.Authentication
{
    public interface IAuthenticationService
    {
        Task<ClaimsPrincipal?> AuthenticateGoogleUserAsync(
            ClaimsPrincipal googlePrincipal);
    }
}
