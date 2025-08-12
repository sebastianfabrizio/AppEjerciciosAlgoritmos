using AppEjerciciosAlgoritmos.Models;

namespace AppEjerciciosAlgoritmos.Service
{
    public interface IEjerciciosService
    {
        string CalcularMontoPagar(Tienda tienda);
        string PromedioNotas(Escuela escuela);
        string ConvertirAMetros(EmpresaTextil empresaTextil);
        string CalcularDatosMontos(Tienda2 tienda2);
    }
}
