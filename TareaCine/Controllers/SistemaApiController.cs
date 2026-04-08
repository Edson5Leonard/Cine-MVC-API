using Microsoft.AspNetCore.Mvc;
using TareaCine.Data;
using TareaCine.Models;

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

    [HttpGet("peliculas/{idEstado}")]
    public IActionResult GetPeliculas(int idEstado) => Ok(_repository.ConsultarCartelera(idEstado));

    [HttpGet("pelicula/{id}")]
    public IActionResult GetPelicula(int id) => Ok(_repository.ObtenerFichaTecnica(id));

    [HttpGet("cines")]
    public IActionResult GetCines() => Ok(_repository.ListarSedes());

    [HttpGet("cine-detalle/{id}")]
    public IActionResult GetCineDetalle(int id)
    {
        var model = new CineViewModel
        {
            Cine = _repository.ListarSedes().FirstOrDefault(c => c.id == id),
            Tarifas = _repository.ListarCostos(id),
            Peliculas = _repository.ListarFunciones(id)

        };
        return Ok(model);
    }
}