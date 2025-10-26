using Core.Auth.Application.Interfaces.Infraestructure;
using MediatR;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Core.Auth.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class AuthController : CommonController
    {
        private readonly IConfiguration _configuration;
        int timelive;                        

        public AuthController(IMediator mediator, IMemoryCacheLocalService memoryCacheLocalService, IRedisCache redisCache, IConfiguration configuration) : base(mediator, memoryCacheLocalService, redisCache)
        {
            this._configuration = configuration;
            if (!int.TryParse(configuration["Settings:AccessTokenLifetimeMinutos"]?.ToString(), out timelive))
                timelive = 60;                            
        }

        //[NOMBRE_CONTROLADOR]-[NOMBRE-METODO]
        [HttpPost("token")]
        public async Task<ActionResult> Exchange()
        {
            OpenIddictRequest request = HttpContext.GetOpenIddictServerRequest() ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
            if (!request.IsClientCredentialsGrantType())
            {
                return BadRequest(new
                {
                    IdSegEx = HttpContext.Request.Headers["IdSegEx"].ToString(),
                    Mensaje = "Error: No se admite el tipo de concesión especificado"
                });
            }
                 
            DateTime expirein = DateTime.Now.AddMinutes(timelive);           

            #region Crear TokenAccess                              
            ClaimsIdentity identity = new(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);           
            identity.AddClaim(OpenIddictConstants.Claims.Subject, "backend");
            identity.AddClaim(OpenIddictConstants.Claims.Scope, "backend");
            identity.AddClaim(OpenIddictConstants.Claims.Audience, _configuration["Settings:JwtAudience"]!);            

            ClaimsPrincipal claimsPrincipal = new(identity);
            claimsPrincipal.SetScopes(request!.GetScopes());
            identity.SetDestinations(ObtenerDestinos);

            Dictionary<string, string?> objItems = new()
            {
                ["creation_date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            AuthenticationProperties authenticationProperties = new(objItems);
            #endregion

            return SignIn(claimsPrincipal, authenticationProperties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }     

        private static IEnumerable<string> ObtenerDestinos(Claim claim)
        {
            // De forma predeterminada, las reclamos NO se incluyen automáticamente en los tokens de acceso e identidad.
            // Para permitir que OpenIddict los serialice, debe especificarse el destino, en el que se indique
            // si deben incluirse en el token de acceso, de identidad o en ambos.
            yield return Destinations.AccessToken;
        }      
    }
}
