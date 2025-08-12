using System.ComponentModel.DataAnnotations;

namespace AppEjerciciosAlgoritmos.Models
{
    public class Tienda2
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede exceder los {0} caracteres.")]
        [Display(Name = "Nombre del Producto")]
        public string? NomProducto { get; set; }
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser un número positivo.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }
        public decimal ImporteCompra { get; set; }
    }
}
