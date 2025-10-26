using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Server;
using System.Text;

namespace Core.Auth.API.Extensions
{
    public static class AuthorizeServicesRegistration
    {
        public static IServiceCollection AddAuthenticationServices(this IServiceCollection services, IConfiguration configuration)
        {
            string sitio = configuration["Settings:Site"]!;
            string issuer = configuration["Settings:JwtIssuer"]!;
            string EncryptionCertificateThumbprint = configuration["Settings:EncryptionCertificateThumbprint"]!;
            string SigningCertificateThumbprint = configuration["Settings:SigningCertificateThumbprint"]!;
            string strEncryptionKey = configuration["Settings:JwtKey"]!;
            string EndpointToken = configuration["Settings:EndpointToken"]!;

            if (!double.TryParse(configuration["Settings:AccessTokenLifetimeMinutos"]?.ToString(), out double timelive))
                timelive = 60;

            services.AddOpenIddict()
                .AddCore(options =>
                {
                    options.UseEntityFrameworkCore()
                    .UseDbContext<DbContext>();
                })

                .AddServer(options =>
                {
                    options.SetTokenEndpointUris($"{sitio}{EndpointToken}");

                    options.AllowClientCredentialsFlow();

                    options.RegisterScopes("backend");

                    options.AddEncryptionKey(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(strEncryptionKey)));

                    options.SetCryptographyEndpointUris($"{sitio}/.well-known/jwks");

                    options.SetConfigurationEndpointUris($"{sitio}/.well-known/openid-configuration");

                    AddEncryptionCertificates(options, EncryptionCertificateThumbprint);

                    AddSigningCertificate(options, SigningCertificateThumbprint);

                    options.UseAspNetCore()

             .EnableTokenEndpointPassthrough()

             .EnableAuthorizationEndpointPassthrough();

                    options.SetIssuer(new Uri(issuer));

                    options.RegisterClaims("scope");

                    options.SetAccessTokenLifetime(TimeSpan.FromMinutes(timelive));

                    options.AddEventHandler<OpenIddictServerEvents.ApplyTokenResponseContext>(configuration =>
                    {
                        configuration.UseInlineHandler(context =>
                        {
                            if (string.IsNullOrEmpty(context.Error))
                            {
                                AuthenticationProperties authenticationProperties = context.Transaction.GetProperty<AuthenticationProperties>(typeof(AuthenticationProperties).FullName!)!;
                                context.Response["creation_date"] = authenticationProperties?.GetString("creation_date");                             
                            }
                            return default;
                        });
                    });
                });

            services.AddHostedService<CredentialClient>();

            return services;
        }
        private static void AddSigningCertificate(OpenIddictServerBuilder options, string SigningCertificateThumbprint)
        {
            if (!string.IsNullOrEmpty(SigningCertificateThumbprint))
                options.AddSigningCertificate(SigningCertificateThumbprint);
            else
                options.AddDevelopmentSigningCertificate();
        }

        private static void AddEncryptionCertificates(OpenIddictServerBuilder options, string EncryptionCertificateThumbprint)
        {
            if (!string.IsNullOrEmpty(EncryptionCertificateThumbprint))
                options.AddEncryptionCertificate(EncryptionCertificateThumbprint);
            else
                options.AddDevelopmentEncryptionCertificate();
        }
     
    }
    public class AuthenticationSettings
    {
        public bool UseNoValidation { get; set; }
    }
}
