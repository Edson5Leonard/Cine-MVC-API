using Microsoft.AspNetCore.Mvc;
using TareaCine.Data;

namespace TareaCine.Controllers
{
    // Solo debe existir UNA clase con este nombre en todo el proyecto
    public class PeliculasController : Controller
    {
        private readonly CineRepository _manager;

        public PeliculasController(IConfiguration config)
        {
            // Usamos la nueva clave de conexión que pusimos en appsettings.json
            var cadena = config.GetConnectionString("CineGlobal_Conn");
            _manager = new CineRepository(cadena);
        }

        // Listado de cartelera o estrenos
        public IActionResult Index(string id = "cartelera")
        {
            int tipoStatus = (id == "cartelera") ? 1 : 2;
            ViewData["Title"] = (id == "cartelera") ? "Cartelera Vigente" : "Próximos Lanzamientos";

            var listado = _manager.ConsultarCartelera(tipoStatus);
            return View(listado);
        }

        // Detalle de una sola película (antes estaba en el otro archivo)
        public IActionResult Detalle(int id)
        {
            var p = _manager.ObtenerFichaTecnica(id);
            if (p == null) return NotFound();
            return View(p);
        }
    }
}