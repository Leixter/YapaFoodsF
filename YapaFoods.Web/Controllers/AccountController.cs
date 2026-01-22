using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Services;
using YapaFoodsF.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace YapaFoods.Web.Controllers;

public class AccountController : Controller
{
    private readonly ApiService _apiService;

    public AccountController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        // 1. Validamos en el SQL Server de la universidad
        var usuario = await _apiService.ValidarUsuario(email, password);

        if (usuario != null)
        {
            // 2. Creamos la "identidad" del usuario
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.RolID.ToString()), // Guardamos el RolID
                new Claim("UsuarioID", usuario.UsuarioID.ToString())

            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. Firmamos la entrada (esto crea la cookie en el navegador)
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            // 4. Tu lógica original de redirección
            if (usuario.RolID == 1) return RedirectToAction("Index", "Admin");
            if (usuario.RolID == 2) return RedirectToAction("Dashboard", "Local");

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "Credenciales incorrectas");
        return View();
    }

    // Para cerrar sesión
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}