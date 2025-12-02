using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Test.Core.Models
{
    [Table("Categoria")]
    public class Categoria
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required]
        [MaxLength(100,ErrorMessage ="El máximo de caracteres para la descripción de la categoria es 100")]
        public string Descripcion { get; set; }

        public ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
    }
}
