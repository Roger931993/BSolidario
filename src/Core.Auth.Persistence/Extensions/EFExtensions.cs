using Core.Auth.Application.Interfaces.Persistence;
using Core.Auth.Persistence.Contexts;
using Core.Auth.Persistence.Repositories.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Auth.Persistence.Extensions
{
    public static class PersistenceServiceExtensions
    {
        public static IServiceCollection AddEFService(this IServiceCollection services, IConfiguration configuration)
        {
            #region SQL
            // Configura la conexión a la base de datos.
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("Logs"));
            });
            //services.AddSqlServer<ApplicationDbContext>(configuration.GetConnectionString("Stamp"));
            #endregion          

            // Configura la conexión a la base de datos.
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddTransient<ILoggRepository, LoggRepository>();


            return services;
        }
    }
}
