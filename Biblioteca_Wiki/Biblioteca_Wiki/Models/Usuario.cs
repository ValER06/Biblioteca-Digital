using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Usuario", Schema = "dbo")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int Id { get; set; }

        [Column("usuario_nombre")]
        public string? Nombre { get; set; }

        [Column("usuario_apellidos")]
        public string? Apellidos { get; set; }

        [Column("correo_usuario")]
        public string? Correo { get; set; }

        [Column("colonia")]
        public string? Colonia { get; set; }

        [Column("calle")]
        public string? Calle { get; set; }

        [Column("edad")]
        public int? Edad { get; set; }

        [Column("contraseña")]
        public string? Contrasena { get; set; }

        [Column("id_rol")]
        public int? IdRol { get; set; }

        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }
        [Column("foto_perfil")]
public string? FotoPerfilUrl { get; set; }

    }
}