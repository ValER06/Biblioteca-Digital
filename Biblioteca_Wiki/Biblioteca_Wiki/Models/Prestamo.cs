using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Prestamo")]
    public class Prestamo
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int LibroId { get; set; }
        public Libro? Libro { get; set; }

        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public string Estado { get; set; } = "Solicitado"; // Estado inicial
    }
}
