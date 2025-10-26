using Core.Auth.Application.DTOs.Base;

namespace Core.Auth.Application.DTOs.UserService
{
    public class GetUserResponse: ResponseBaseError
    {
        public UserDto? user { get; set; }
        public List<user_roleDto>? user_role { get; set; }
    }

    public class UserDto
    {
        public int? user_id { get; set; }
        public string? user_name { get; set; }
        public string? password { get; set; }
        public string? first_name { get; set; }
        public string? last_name { get; set; }
        public string? email { get; set; }
        public string? date_join { get; set; }
        public string? last_login { get; set; }
        public string? email_verified { get; set; }
        public string? profile_photo_path { get; set; }
        public string? access_token { get; set; }
    }

    public class user_roleDto
    {
        public int? user_role_id { get; set; }
        public int? user_id { get; set; }
        public int? role_id { get; set; }

        public roleDto? role { get; set; }
    }

    public class roleDto {
        public int? role_id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public string? slug { get; set; }
    }
}
