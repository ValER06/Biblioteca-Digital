using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Contacto")]
    public class Contacto
    {
        [Key]
        [Column("id_contacto")]
        public int Id { get; set; }

        [Column("telefono")]
        public string? Telefono { get; set; }

        [Column("facebook")]
        public string? Facebook { get; set; }

        [Column("instagram")]
        public string? Instagram { get; set; }

        [Column("correo")]
        public string? Correo { get; set; }

        [Column("direccion")]
        public string? Direccion { get; set; }
    }
}
