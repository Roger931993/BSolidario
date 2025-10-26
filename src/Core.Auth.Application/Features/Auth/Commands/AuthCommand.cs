using Core.Auth.Application.DTOs.Base;
using MediatR;

namespace Core.Auth.Application.Features.Auth.Commands
{
    public class AuthCommand : RequestBase<AuthRequest>, IRequest<ResponseBase<AuthResponse>>
    {
    }

    public class AuthRequest
    {
        public string? email { get; set; }
        public string? password { get; set; }
    }

    public class AuthResponse
    {
        public int CodeError { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsSuccesfull { get; set; } = true;      
    }
}
