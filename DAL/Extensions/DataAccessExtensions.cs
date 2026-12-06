using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.Extensions
{
    public static class DataAccessExtensions
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("LMSConnection")
                ?? throw new InvalidOperationException(
                    "LMSConnection connection string is missing.");

            services.AddDbContext<LmsDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}