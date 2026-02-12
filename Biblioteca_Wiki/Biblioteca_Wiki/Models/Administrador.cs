using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Administrador", Schema = "dbo")]
    public class Administrador
    {
        [Key]
        [Column("id_administrador")]
        public int Id { get; set; }

        [Required]
        [Column("nombre_administrador")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Column("apellido_administrador")]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [Column("correo_electronico")]
        public string Correo { get; set; } = string.Empty;

        [Required]
[Column("contraseña")]
public string Contrasena { get; set; } = string.Empty;

[Column("id_rol")]
public int IdRol { get; set; }

[ForeignKey("IdRol")]
public Rol? Rol { get; set; }

    }
}
