
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RoomyaFE.Models.Auth;
using RoomyaFE.Services;
using System.Security.Claims;
using System.Net.Http.Json;

namespace RoomyaFE.Controllers;

public class AuthController : Controller
{
    private readonly ApiClient _api;

    public AuthController(ApiClient api) => _api = api;

    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        var resp = await _api.PostAsync("api/auth/login", new { usuario = vm.Usuario, clave = vm.Clave });
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Usuario o clave inválidos.");
            return View(vm);
        }

        var payload = await resp.Content.ReadFromJsonAsync<LoginPayload>();
        if (payload is null || string.IsNullOrEmpty(payload.token))
        {
            ModelState.AddModelError("", "Error al iniciar sesión.");
            return View(vm);
        }

        HttpContext.Session.SetString("jwt", payload.token);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, vm.Usuario),
            new Claim(ClaimTypes.Role, payload.perfil ?? "Invitado")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Remove("jwt");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Denied() => Content("Acceso denegado.");

    private sealed class LoginPayload
    {
        public string token { get; set; } = "";
        public string? perfil { get; set; }
    }
}
