using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Services;
using YapaFoods.Web.Models; // Esto quita el error de 'Reserva'

[Authorize]
public class ReservasController : Controller
{
    private readonly ApiService _apiService;

    public ReservasController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpPost]
    public async Task<IActionResult> Reservar(int ofertaId)
    {
        var userIdStr = User.FindFirst("UsuarioID")?.Value;
        if (string.IsNullOrEmpty(userIdStr)) return Content("Error: logueate de nuevo");

        var userId = int.Parse(userIdStr);

        // Creamos la reserva usando explícitamente el modelo de la Web
        var nuevaReserva = new YapaFoods.Web.Models.Reserva
        {
            OfertaID = ofertaId,
            UsuarioID = userId,
            FechaReserva = DateTime.Now,
            EstadoReserva = "Pendiente" // Nombre de columna corregido
        };

        var exito = await _apiService.CrearReservaAsync(nuevaReserva);

        if (exito) return RedirectToAction("MisPedidos");

        return Content($"Fallo al reservar. Usuario {userId}, Oferta {ofertaId}.");
    }


    public async Task<IActionResult> MisPedidos()
    {
       
        var userIdStr = User.FindFirst("UsuarioID")?.Value ?? "0";
        var userId = int.Parse(userIdStr);

        var misReservas = await _apiService.GetReservasByUsuarioAsync(userId);
        return View(misReservas);
    }
}