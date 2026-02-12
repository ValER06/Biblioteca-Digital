using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca_Wiki.Models
{
    [Table("Libros")]
    public class Libro
    {
        [Key]
        [Column("id_libro")]
        public int IdLibro { get; set; }

        [Column("description_libro")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("signatura_tipografica")]
        public string? SignaturaTipografica { get; set; }

        [Column("no_adquisicion")]
        public string? NoAdquisicion { get; set; }

        [Column("id_materia")]
        public int? IdMateria { get; set; }

        [ForeignKey("IdMateria")]
        public Materia? Materia { get; set; }

        [Column("id_rango")]
        public int? IdRango { get; set; }

        [Column("vols")]
        public int? Volumenes { get; set; }

        [Column("id_notarjeta")]
        public int? IdNoTarjeta { get; set; }

        [Column("id_editorial")]
        public string? IdEditorial { get; set; }  // nchar en SQL, no int

        [Column("autor")]
        public string? Autor { get; set; }

        [Column("id_lugar")]
        public string? IdLugar { get; set; }  // nchar en SQL

        [Column("fecha_edicion")]
        public int? FechaEdicion { get; set; }  // en tu SQL es INT

        [Column("no_edicion")]
        public int? NoEdicion { get; set; }

        [Column("no_paginas")]
        public int? NoPaginas { get; set; }

        [Column("ISBN")]
        public string? ISBN { get; set; }

        [Column("ejemplares")]
        public int? Ejemplares { get; set; }

        [Column("id_status")]
        public int? IdStatus { get; set; }

        [ForeignKey("IdStatus")]
        public Status? Status { get; set; }

        [Column("FechaRegistro")]
        public DateTime? FechaRegistro { get; set; }

        [Column("ImagenRuta")]
        public string? ImagenRuta { get; set; }
      
      [Column("Nombre")]
 public string Nombre { get; set; } = string.Empty;



    }
}
