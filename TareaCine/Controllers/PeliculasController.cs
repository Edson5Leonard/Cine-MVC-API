using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TareaCine.Models;

public class PeliculasController : Controller
{
    private readonly IHttpClientFactory _factory;
    public PeliculasController(IHttpClientFactory factory) => _factory = factory;

    private string BaseUrl => $"{Request.Scheme}://{Request.Host}/api/SistemaApi";

    public async Task<IActionResult> Index(string id = "cartelera")
    {
        int estado = (id == "cartelera") ? 1 : 2;
        var client = _factory.CreateClient();
        var response = await client.GetAsync($"{BaseUrl}/peliculas/{estado}");
        var json = await response.Content.ReadAsStringAsync();
        var model = JsonSerializer.Deserialize<List<Pelicula>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return View(model);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync($"{BaseUrl}/pelicula/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();
        var json = await response.Content.ReadAsStringAsync();
        var model = JsonSerializer.Deserialize<Pelicula>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return View(model); // <--- Busca Views/Peliculas/Detalle.cshtml
    }
}