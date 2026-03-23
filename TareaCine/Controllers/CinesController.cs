using Microsoft.AspNetCore.Mvc;
using TareaCine.Data;
using TareaCine.Models;

namespace TareaCine.Controllers
{
    public class CinesController : Controller
    {
        private readonly CineRepository _repo;

        public CinesController(IConfiguration config)
        {
            var stringConexion = config.GetConnectionString("CineGlobal_Conn");
            _repo = new CineRepository(stringConexion);
        }

        public IActionResult Index()
        {
            var sedes = _repo.ListarSedes();
            return View(sedes);
        }

        public IActionResult Detalle(int id)
        {
            var viewModel = new CineViewModel
            {
                Cine = _repo.ObtenerSede(id),
                Tarifas = _repo.ListarCostos(id),
                Peliculas = _repo.ListarFunciones(id)
            };

            if (viewModel.Cine == null) return NotFound();
            return View(viewModel);
        }
    }
}