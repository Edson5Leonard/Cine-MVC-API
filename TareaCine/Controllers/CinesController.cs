using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TareaCine.Models;

namespace TareaCine.Controllers
{
    public class CinesController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public CinesController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        private string GetBaseUrl() => $"{Request.Scheme}://{Request.Host}/api/SistemaApi";

        // Listado de cines
        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient();
            var response = await client.GetAsync($"{GetBaseUrl()}/cines");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var cines = JsonSerializer.Deserialize<List<Cine>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(cines);
            }
            return View(new List<Cine>());
        }

        // Ficha del cine (Tarifas y Películas)
        public async Task<IActionResult> Detalle(int id)
        {
            var client = _clientFactory.CreateClient();
            // Llamada al endpoint compuesto de la API
            var response = await client.GetAsync($"{GetBaseUrl()}/cine-detalle/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var model = JsonSerializer.Deserialize<CineViewModel>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(model);
            }
            return NotFound();
        }
    }
}