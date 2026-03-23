using Microsoft.AspNetCore.Mvc;
using TareaCine.Data;
using TareaCine.Models;

namespace TareaCine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SistemaApiController : ControllerBase
    {
        private readonly CineRepository _repository;

        public SistemaApiController(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("CineGlobal_Conn");
            _repository = new CineRepository(connectionString);
        }

        // ENDPOINT: api/SistemaApi/peliculas/1
        [HttpGet("peliculas/{idEstado}")]
        public IActionResult GetPeliculas(int idEstado)
        {
            var datos = _repository.ConsultarCartelera(idEstado);
            return Ok(datos);
        }

        // ENDPOINT: api/SistemaApi/cines
        [HttpGet("cines")]
        public IActionResult GetCines()
        {
            var datos = _repository.ListarSedes();
            return Ok(datos);
        }

        // ENDPOINT: api/SistemaApi/pelicula/5
        [HttpGet("pelicula/{id}")]
        public IActionResult GetPelicula(int id)
        {
            var p = _repository.ObtenerFichaTecnica(id);
            if (p == null) return NotFound();
            return Ok(p);
        }
    }
}
