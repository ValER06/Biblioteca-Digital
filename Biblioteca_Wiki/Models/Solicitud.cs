using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Solicitud")]
    public class Solicitud
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        [ForeignKey("Libro")]
        public int LibroId { get; set; }

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;
        public DateTime? FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public string? Estado { get; set; } = "Pendiente";

        public required Usuario? Usuario { get; set; }
        public required Libro? Libro { get; set; }
    }
}