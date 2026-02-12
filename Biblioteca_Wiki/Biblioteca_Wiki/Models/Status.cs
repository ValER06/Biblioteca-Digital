using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Status")]
    public class Status
    {
        [Key]
        [Column("id_status")]
        public int IdStatus { get; set; }

        [Column("description_status")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("fecha_status")]
        public DateTime FechaStatus { get; set; }

        // Relación inversa (opcional)
        public ICollection<Libro>? Libros { get; set; }
    }
}
