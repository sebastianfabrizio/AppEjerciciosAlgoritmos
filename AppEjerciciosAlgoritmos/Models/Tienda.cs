using System.ComponentModel.DataAnnotations;

namespace AppEjerciciosAlgoritmos.Models
{
    public class Tienda
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(50, ErrorMessage = "El {0} no puede exceder los {1} caracteres.")]
        [Display(Name = "Producto")]
        public string? Producto { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El {0} debe ser mayor que cero.")]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "La {0} debe ser al menos {1}.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }
    }
}
