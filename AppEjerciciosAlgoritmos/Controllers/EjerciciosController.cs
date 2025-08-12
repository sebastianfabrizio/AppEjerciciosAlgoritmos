using AppEjerciciosAlgoritmos.Models;
using AppEjerciciosAlgoritmos.Service;
using Microsoft.AspNetCore.Mvc;

namespace AppEjerciciosAlgoritmos.Controllers
{
    public class EjerciciosController : Controller
    {
        private readonly IEjerciciosService _ejerciciosService;

        public EjerciciosController(IEjerciciosService ejerciciosService)
        {
            _ejerciciosService = ejerciciosService;
        }

        [HttpGet]
        public IActionResult MontoPagarTienda()
        {
            return View(new Tienda());
        }

        [HttpPost]
        public IActionResult MontoPagarTienda(Tienda tienda)
        {
            if (!ModelState.IsValid)
            {
                return View(tienda);
            }

            ViewBag.Resultado = _ejerciciosService.CalcularMontoPagar(tienda);
            return View();
        }


        [HttpGet]
        public IActionResult Promedio()
        {
            return View(new Escuela());
        }

        [HttpPost]
        public IActionResult Promedio(Escuela escuela)
        {
            if (!ModelState.IsValid)
            {
                return View(escuela);
            }
            ViewBag.Resultado = _ejerciciosService.PromedioNotas(escuela);
            return View();
        }

        [HttpGet]
        public IActionResult ConvertirAMetros()
        {
            return View(new EmpresaTextil());
        }

        [HttpPost]
        public IActionResult ConvertirAMetros(EmpresaTextil empresaTextil)
        {
            if (!ModelState.IsValid)
            {
                return View(empresaTextil);
            }
            ViewBag.Resultado = _ejerciciosService.ConvertirAMetros(empresaTextil);
            return View();
        }

        [HttpGet]
        public IActionResult DatosMontos()
        {
            return View(new Tienda2());
        }

        [HttpPost]
        public IActionResult DatosMontos(Tienda2 tienda2)
        {
            if (!ModelState.IsValid)
            {
                return View(tienda2);
            }
            ViewBag.Resultado = _ejerciciosService.CalcularDatosMontos(tienda2);
            return View();
        }
    }
}
