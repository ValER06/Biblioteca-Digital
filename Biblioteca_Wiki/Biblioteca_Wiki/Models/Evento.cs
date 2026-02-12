using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Eventos")]
    public class Evento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Titulo { get; set; }

        [Required]
        public required string Descripcion { get; set; }

        public string? ImagenRuta { get; set; }

        public DateTime Fecha { get; set; }

        public ICollection<Asistencia>? Asistencias { get; set; }
    }
}