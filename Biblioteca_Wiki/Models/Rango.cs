using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Rango", Schema = "dbo")]
    public class Rango
    {
        [Key]
        [Column("id_rango")]
        public int IdRango { get; set; }

        [Column("rango_description")]
        public string? Descripcion { get; set; }

        // Propiedad calculada, que genera el nombre a partir de la descripción
        [NotMapped]
        public string Nombre => Descripcion ?? string.Empty;
    }
}
