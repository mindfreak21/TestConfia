using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Test.Core.Models
{
    [Table("Incidencia")]
    public class Incidencia
    {
        [Key]
        public int IncidenciaId { get; set; }

        [Required]
        [MaxLength(50,ErrorMessage = "El titulo solo puede tener 50 caracteres")]
        public string Titulo { get; set; }

        [ForeignKey("CategoriaId")]
        public int CategoriaId { get; set; }

        [ForeignKey("nivelId")]
        public int NivelSeguridadId { get; set; }

        [Required]
        bool estado { get; set; } = false;

        [Required]
        public DateTime FechaRegistro { get; set; }

        [Required] 
        [StringLength(int.MaxValue)] 
        [DataType(DataType.MultilineText)]
        public string Notas { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "El estado solo puede tener 50 caracteres")]
        public string Estado { get; set; }

    }
}
