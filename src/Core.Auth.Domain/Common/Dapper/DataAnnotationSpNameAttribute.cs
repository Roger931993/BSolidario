namespace Core.Auth.Domain.Common.Dapper
{
    public class DataAnnotationSpNameAttribute :Attribute
    {
        public string SpName { get;}
        public DataAnnotationSpNameAttribute(string spName)
        {
            SpName = spName;
        }
    }
}
