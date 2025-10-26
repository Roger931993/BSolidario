namespace Core.Auth.Application.DTOs.Firebase
{
    public class UsersDto
    {
        public string? uid { get; set; }
        public string? email { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? name { get; set; }
        public string? password { get; set; }
        public string? status { get; set; }        
        public string? userName { get; set; }
        public bool isAdmin { get; set; }
    }
}
