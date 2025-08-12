using System.ComponentModel.DataAnnotations;

namespace AppEjerciciosAlgoritmos.Models
{
    public class EmpresaTextil
    {
        //telas en metros introducidas en un input
        //convertir en centimetros, pulgadas, pies y yardas
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(50, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del cliente")]
        public string? NomCliente { get; set; }
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0.01, 10000, ErrorMessage = "El campo {0} debe ser mayor que {1} y menor que {2}.")]
        public double Metros { get; set; }
    }
}
