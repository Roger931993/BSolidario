using AutoMapper;
using Core.Auth.Application.DTOs.Base;
using Core.Auth.Application.Features.Auth.Commands;
using Core.Auth.Application.Interfaces.Base;
using Core.Auth.Application.Interfaces.Infraestructure;
using Core.Auth.Domain.Common;
using static Core.Auth.Domain.Enums.EnumTypes;

namespace Core.Auth.Application.Features.Auth.Handlers
{
    public class AuthCommandHandler : BaseCommand, IDecoradorRequestHandler<AuthCommand, ResponseBase<AuthResponse>>
    {       

        public AuthCommandHandler(IErrorCatalogException errorCatalogException, IRedisCache redisCache, IMemoryCacheLocalService memoryCacheLocalService, IMapper mapper) : base(errorCatalogException, redisCache, memoryCacheLocalService, mapper)
        {          
        }

        public async Task<ResponseBase<AuthResponse>> Handle(AuthCommand request, CancellationToken cancellationToken)
        {
            AuthRequest dataRequest = request.Request!;
            AuthResponse objResponse = new AuthResponse();
            Guid IdTraking = (Guid)request.IdTraking!;            
            DataCacheLocal cachelocal = await _memoryCacheLocalService.GetCachedData(IdTraking.ToString());

            try
            {
                
            }
            catch (Exception ex)
            {
                await AddLogError(dataRequest, 500, ex, cachelocal);
                return await ErrorResponse<AuthResponse>(request.IdTraking, (int)TypeError.ErrorGenerico, Status: 500, messageError: ex.Message!);
            }
            return await OkResponse(objResponse);
        }
    }
}
