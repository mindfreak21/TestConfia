using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Test.Core.Models
{
    public class User
    {
        [Key]
        [Required]
        [MaxLength(25,ErrorMessage = "El limite de caracteres para este campo es 25")]
        public string userId { get; set; }

        [Required]
        [MaxLength(150,ErrorMessage = "El limite de caracteres para este campo es 25")]
        public string name { get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; }

        [Required]
        [RegularExpression(
        @"^(?=.{10,}$)(?=.*[A-Z])(?=.*[^A-Za-z0-9]).*$",
        ErrorMessage = "La contraseña debe tener al menos 10 caracteres, incluir al menos una letra mayúscula y al menos un carácter especial.")]
        public string password { get; set; }
        public bool active { get; set; } = false;
    }
}
