using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Editorial", Schema = "dbo")]
    public class Editorial
    {
        [Key]
        [Column("id_editorial")]
        public int Id { get; set; }

        [Column("nombre_editorial")]
        public string? Nombre { get; set; }
    }
}
