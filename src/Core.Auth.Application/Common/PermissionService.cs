using Core.Auth.Application.Interfaces;
using Core.Auth.Application.Interfaces.Infraestructure;
using Core.Auth.Domain.Models;
using Microsoft.Extensions.Configuration;

namespace Core.Auth.Application.Common
{
    public class PermissionService : IPermissionService
    {
        private readonly IRedisCache _redisCache;
        private readonly IConfiguration _configuration;

        //private readonly IPermissionRepository _permissionRepository;

        public PermissionService(IRedisCache redisCache, IConfiguration configuration)//, IPermissionRepository permissionRepository)
        {
            _redisCache = redisCache;
            this._configuration = configuration;
            //_permissionRepository = permissionRepository;
        }

        public async Task<bool> HasPermissionAsync(string idSession, string Verb, string permission)
        {
            bool blnFlagAuth = _configuration["AuthenticationSettings:UseNoValidation"] == "True" ? true : false;
            if (blnFlagAuth)
                return true;

            if (string.IsNullOrEmpty(idSession))
                return false;

            List<ConsultaPermission> userPermissions = await _redisCache.GetAsync<List<ConsultaPermission>>($"{idSession}-PermissionBackEnd");

            //if (userPermissions == null)
            //{
            //  userPermissions = await _permissionRepository.GetUserPermissionsAsync(userId);
            //  await _redisCache.SetAsync($"permissions:{userId}", userPermissions);
            //}

            if (userPermissions == null)
                return false;

            return userPermissions.Any(x => x.Accion == Verb && x.Name == permission);
        }
    }
}
