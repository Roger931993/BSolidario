namespace Core.Auth.Domain.Models
{
    public class ConsultaPermission
    {
        public string Accion { get; set; }
        public string Description { get; set; }
        public string Model { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int Type { get; set; }
    }
}
