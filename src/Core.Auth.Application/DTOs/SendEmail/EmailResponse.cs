using Core.Auth.Application.DTOs.Base;

namespace Core.Auth.Application.DTOs.SendEmail
{
    public class EmailResponse: ResponseBaseError
    {
        public string status { get; set; }
    }
}