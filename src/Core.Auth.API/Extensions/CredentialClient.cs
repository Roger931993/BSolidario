using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;

namespace Core.Auth.API.Extensions
{
    public class CredentialClient : IHostedService
    {
        readonly IConfiguration iConfiguration;
        readonly IServiceProvider iServiceProvider;
        public CredentialClient(IConfiguration iConfiguration, IServiceProvider iServiceProvider)
        {
            this.iConfiguration = iConfiguration;
            this.iServiceProvider = iServiceProvider;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using IServiceScope scope = iServiceProvider.CreateScope();
            DbContext context = scope.ServiceProvider.GetRequiredService<DbContext>();
            await context.Database.EnsureCreatedAsync(cancellationToken);

            IOpenIddictApplicationManager manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

            if (await manager.FindByClientIdAsync(iConfiguration["Settings:ClientId"]!, cancellationToken) is null)
            {
                await manager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = iConfiguration["Settings:ClientId"],
                    ClientSecret = iConfiguration["Settings:ClientSecret"],
                    DisplayName = "Urban",
                    Permissions =
             {
                 OpenIddictConstants.Permissions.Endpoints.Authorization,
                 OpenIddictConstants.Permissions.Endpoints.Token,
                 OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                 OpenIddictConstants.Permissions.Scopes.Email,
                 OpenIddictConstants.Permissions.Scopes.Profile,
                 OpenIddictConstants.Permissions.Scopes.Roles,
                 OpenIddictConstants.Permissions.Prefixes.Scope + "backend"
             }
                }, cancellationToken);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
