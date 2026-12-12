
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

using DAL.Queries;
namespace BLL.Authentication
{
    public class AuthenticationService
    {
        private readonly AuthenticationQueries _queries;
        public AuthenticationService(
            LmsDbContext context,
            IConfiguration configuration,
            ILogger<AuthenticationService> logger)
        {
            _queries = new AuthenticationQueries(context, configuration, logger);
        }

        public Task<ClaimsPrincipal?> AuthenticateGoogleUserAsync(
            ClaimsPrincipal googlePrincipal)
            => _queries.AuthenticateGoogleUserAsync(googlePrincipal);
    }
}
