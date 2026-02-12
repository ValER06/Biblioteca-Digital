using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Materia")]
    public class Materia
    {
        [Key]
        [Column("id_materia")]
        public int IdMateria { get; set; }
        public string Nombre { get; set; } = string.Empty;
[NotMapped]
public int Id => IdMateria;


        [Column("description_materia")]
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Libro>? Libros { get; set; }
    }
}
