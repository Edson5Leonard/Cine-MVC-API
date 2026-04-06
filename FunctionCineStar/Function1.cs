using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SqlServer.Server;
using TareaCine.Data;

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

        

        [Function("GetPeliculas")] // <--- DEBE SER [Function], NO [FunctionName]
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

        
        

        
    }
}