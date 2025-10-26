using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Auth.Domain.Models.Procedures
{
    public class SpsBuscarTablaCatalogoResult
    {
        [Column("JsonData")]
        public string JsonData { get; set; } = string.Empty;
    }
}
