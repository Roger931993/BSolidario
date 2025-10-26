using Core.Auth.Application.DTOs.Base;

namespace Core.Auth.Application.DTOs.UserService
{
    public class RegisterLastLoginResponse: ResponseBaseError
    {
        public int? user_id { get; set; }
        public string? user_name { get; set; }
        public string? email { get; set; }
        public string? last_login { get; set; }
    }
}
