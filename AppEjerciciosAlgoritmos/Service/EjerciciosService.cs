
using AppEjerciciosAlgoritmos.Models;

namespace AppEjerciciosAlgoritmos.Service
{
    public class EjerciciosService : IEjerciciosService
    {
        public string CalcularDatosMontos(Tienda2 tienda2)
        {
            decimal importeTotal = tienda2.Cantidad * tienda2.ImporteCompra;
            decimal descuento = 0.11m * importeTotal;
            decimal importePagar = importeTotal - descuento;
            return $"El producto {tienda2.NomProducto} tiene un importe total de S/ {importeTotal:F2}, " +
                   $"con un descuento del 11% de S/ {descuento:F2}, " +
                   $"por lo que el importe a pagar es S/ {importePagar:F2}.";
        }

        public string CalcularMontoPagar(Tienda tienda)
        {
            decimal resultado = tienda.Precio * tienda.Cantidad;
            return $"El monto a pagar por el producto {tienda.Producto} es S/ {resultado:F2}";
        }

        public string ConvertirAMetros(EmpresaTextil empresaTextil)
        {
            double centimetros = empresaTextil.Metros * 100;
            double pulgadas = centimetros / 2.54;
            double pies = pulgadas / 12;
            double yardas = pies / 3;
            return $"El cliente {empresaTextil.NomCliente} ha solicitado {empresaTextil.Metros} metros de tela, lo que equivale a:\n" +
                   $"{centimetros:F2} centímetros,\n" +
                   $"{pulgadas:F2} pulgadas,\n" +
                   $"{pies:F2} pies,\n" +
                   $"{yardas:F2} yardas.";
        }

        public string PromedioNotas(Escuela escuela)
        {
            double promedio = (escuela.Nota1 + escuela.Nota2 + escuela.Nota3) / 3.0;
            return $"El promedio de notas del alumno {escuela.Alumno} es {promedio:F2}";
        }
    }
}
