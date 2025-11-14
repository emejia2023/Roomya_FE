
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomyaFE.Models;
using RoomyaFE.Services;
using System.Net.Http.Json;

namespace RoomyaFE.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly ApiClient _api;
    public ClientesController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        var r = await _api.GetAsync("api/clientes");
        if (!r.IsSuccessStatusCode) return Content("Error llamando API: " + r.StatusCode);
        var data = await r.Content.ReadFromJsonAsync<List<Cliente>>() ?? new();
        return View(data);
    }

    [Authorize(Policy = "CanEditClientes")]
    [HttpGet]
    public IActionResult Create() => View(new Cliente());

    [Authorize(Policy = "CanEditClientes")]
    [HttpPost]
    public async Task<IActionResult> Create(Cliente c)
    {
        var r = await _api.PostAsync("api/clientes", c);
        if (!r.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "No se pudo crear el cliente.");
            return View(c);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "CanEditClientes")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var r = await _api.GetAsync($"api/clientes/{id}");
        if (!r.IsSuccessStatusCode) return NotFound();
        var cli = await r.Content.ReadFromJsonAsync<Cliente>();
        return View(cli);
    }

    [Authorize(Policy = "CanEditClientes")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Cliente c)
    {
        var r = await _api.PutAsync($"api/clientes/{id}", c);
        if (!r.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "No se pudo actualizar.");
            return View(c);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _api.GetAsync($"api/clientes/{id}");
        if (!r.IsSuccessStatusCode) return NotFound();
        var cli = await r.Content.ReadFromJsonAsync<Cliente>();
        return View(cli);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var r = await _api.DeleteAsync($"api/clientes/{id}");
        if (!r.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "No se pudo eliminar.");
            return RedirectToAction(nameof(Index));
        }
        return RedirectToAction(nameof(Index));
    }
}
