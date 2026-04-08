using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SqlServer.Server;
using TareaCine.Data;
using TareaCine.Models;

namespace FunctionCineStar
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;

        private readonly CineRepository cineRepositor;

        public Function1(ILogger<Function1> logger, CineRepository _cineRepositor) 
        {

            cineRepositor = _cineRepositor;
            _logger = logger;
        }

        

        [Function("GetPeliculas")] 
        public IActionResult GetPeliculas(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "peliculas/{idEstado}")] HttpRequest req,
            int idEstado)
        {
            var data = cineRepositor.ConsultarCartelera(idEstado);
            return new OkObjectResult(data);
        }

        [Function("GetCineDetalle")]
        public IActionResult GetCineDetalle(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "cine/{id}")] HttpRequest req,
            int id)
        {
            var sedes = cineRepositor.ListarSedes();
            var model = new
            {
                Cine = sedes.Find(c => c.id == id),
                Tarifas = cineRepositor.ListarCostos(id),
                Peliculas = cineRepositor.ListarFunciones(id)
            };
            return new OkObjectResult(model);
        }


        [Function("GetPeliculaById")]
        public IActionResult GetPeliculaById(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "peliculas/{id}")] HttpRequest req,
            int id)
        {
            var peliculas = cineRepositor.ConsultarCartelera(0); 
            var pelicula = peliculas.FirstOrDefault(p => p.id == id);
            if (pelicula == null)
            {
                return new NotFoundObjectResult("Pelicula no encontrada");
            }
            return new OkObjectResult(pelicula);
        }

        [Function("GetCualquiera")]
        public static IActionResult GetCualquiera(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "cualquiera")] HttpRequest req,
        ILogger log)
        {
            log.LogInformation("Leyendo cualquier cosa desde la consulta.");
            string valor = req.Query["valor"];
            if (string.IsNullOrEmpty(valor))
            {
                return new BadRequestObjectResult("Por favor envía un texto con ?valor=algo");
            }
            return new OkObjectResult(new { mensaje = "Esto es cualquier cosa", valor });
        }

        [Function("GetCines")]
        public IActionResult GetCines(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "cines")] HttpRequest req,
        ILogger log)
        {
            log.LogInformation("Obteniendo lista de cines");
            var cines = cineRepositor.ListarSedes();
            return new OkObjectResult(cines);
        }
    }

}