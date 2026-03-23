using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TareaCine.Models;

namespace TareaCine.Controllers
{
    public class CarteleraController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public CarteleraController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Listado(string id = "cartelera")
        {
            int estado = (id == "cartelera") ? 1 : 2;

            // 1. Preparar el cliente
            var client = _clientFactory.CreateClient();
            var urlBase = $"{Request.Scheme}://{Request.Host}";

            // 2. Llamada a la API interna
            var response = await client.GetAsync($"{urlBase}/api/SistemaApi/peliculas/{estado}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                // 3. Deserializar JSON a objetos C#
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var model = JsonSerializer.Deserialize<List<Pelicula>>(json, opciones);

                ViewData["Title"] = (id == "cartelera") ? "Cartelera" : "Próximos Estrenos";
                return View(model);
            }

            return View(new List<Pelicula>());
        }
    }
}