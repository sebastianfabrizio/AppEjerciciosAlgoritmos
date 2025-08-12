using System.ComponentModel.DataAnnotations;

namespace AppEjerciciosAlgoritmos.Models
{
    public class Escuela
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(100, ErrorMessage = "El {0} no puede exceder los {1} caracteres.")]
        [Display(Name = "Alumno")]
        public string? Alumno { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0, 20, ErrorMessage = "La {0} debe estar entre {1} y {2}.")]
        [Display(Name = "Nota 1")]
        public double Nota1 { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0, 20, ErrorMessage = "La {0} debe estar entre {1} y {2}.")]
        [Display(Name = "Nota 2")]
        public double Nota2 { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0, 20, ErrorMessage = "La {0} debe estar entre {1} y {2}.")]
        [Display(Name = "Nota 3")]
        public double Nota3 { get; set; }
    }
}
