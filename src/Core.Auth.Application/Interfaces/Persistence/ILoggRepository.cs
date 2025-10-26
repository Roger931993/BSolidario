using Core.Auth.Domain.Entities;
using Core.Auth.Domain.Models;

namespace Core.Auth.Application.Interfaces.Persistence
{
    public interface ILoggRepository
    {       
        Task<api_log_auth_header> SaveHeader(LoggingMdl model);
        Task<List<api_log_auth_detail>> SaveDetails(List<api_log_auth_detail> model);
    }
}
