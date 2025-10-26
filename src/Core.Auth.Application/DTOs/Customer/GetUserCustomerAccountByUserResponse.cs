using static Core.Auth.Domain.Enums.EnumTypes;

namespace Core.Auth.Application.DTOs.Customer
{
    public class GetUserCustomerAccountByUserResponse
    {
        public List<user_customer_accountDto>? user_customer_account { get; set; }
    }

    public class user_customer_accountDto
    {
        public int? user_customer_account_id { get; set; }
        public int? user_id { get; set; }
        public int? customer_id { get; set; }
        public int? customer_account_id { get; set; }
        public customerDto? customer { get; set; }
        public customer_accountDto? customer_account { get; set; }
    }

    public class customerDto
    {
        public int? customer_id { get; set; }
        public string? name { get; set; }
        public string? commercial_name { get; set; }
        public string? country { get; set; }
        public string? rfc { get; set; }
        public string? municipality { get; set; }
        public string? colony { get; set; }
        public string? state { get; set; }
        public string? post_code { get; set; }
        public string? tax_regime { get; set; }
        public TypePerson? person_type { get; set; }
        public string? number_ext { get; set; }
        public string? number_int { get; set; }
        public string? address { get; set; }
        public string? tax_id { get; set; }
    }
    public class customer_accountDto
    {
        public int? customer_account_id { get; set; }
        public int? customer_id { get; set; }
        public string? number_account { get; set; }
        public string? description { get; set; }
        public string? payment_form { get; set; }
        public string? use_cfdi { get; set; }
        public string? currency { get; set; }
        public string? series { get; set; }
        public int? payment_time { get; set; }
        public string? series_complemento { get; set; }

    }
}
