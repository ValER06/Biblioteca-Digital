using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Favorito")]
    public class Favorito
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }  // <-- Este campo es NECESARIO

        [ForeignKey("Libro")]
        public int LibroId { get; set; }    // <-- Este también

        public Usuario Usuario { get; set; } = null!;
        public Libro Libro { get; set; } = null!;
        
    }
    
}
