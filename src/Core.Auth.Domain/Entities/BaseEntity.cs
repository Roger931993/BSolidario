using static Core.Auth.Domain.Enums.EnumTypes;

namespace Core.Auth.Domain.Entities
{
    public class BaseEntity
    {
        public TypeStatus? status { get; set; }
        public DateTime? date_create { get; set; }
        public DateTime? date_update { get; set; }

    }
}
