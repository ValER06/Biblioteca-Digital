using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Rol", Schema = "dbo")]
    public class Rol
    {
        [Key]
        [Column("id_rol")]
        public int Id { get; set; }

        [Required]
        [Column("rol_description")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
