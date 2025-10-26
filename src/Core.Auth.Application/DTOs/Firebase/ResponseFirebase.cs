namespace Core.Auth.Application.DTOs.Firebase
{
    public class ResponseFirebase
    {
        public UserCredentialDto? infoUser { get; set; }
        public string? urlRestorePassword { get; set; }
        public bool Success { get; set; }
        public int CodeError { get; set; }
        public string MensajeError { get; set; }
    }

    public class UserCredentialDto
    {
        public string? Uid { get; set; }
        public UserInfoDto? UserInfo { get; set; }
    }

    public class UserInfoDto
    {
        public string? Uid { get; set; }
        public string? FederatedId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public bool? IsEmailVerified { get; set; }
        public string? PhotoUrl { get; set; }
        public bool? IsAnonymous { get; set; }
    }
}
