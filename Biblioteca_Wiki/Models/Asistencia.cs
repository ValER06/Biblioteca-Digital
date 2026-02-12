using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Asistencias")]
    public class Asistencia
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public int EventoId { get; set; }

        public bool Asistira { get; set; }

        public Usuario? Usuario { get; set; }

        public Evento? Evento { get; set; }
    }
}
