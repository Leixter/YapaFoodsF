using Microsoft.AspNetCore.Mvc;
using YapaFoodsF.Models;
using YapaFoodsF.Data; // Esto permite encontrar el ApplicationDbContext
using Microsoft.EntityFrameworkCore;
namespace YapaFoodsF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservasController : ControllerBase
    {
        // CAMBIO: Usamos ApplicationDbContext en lugar de AppDbContext
        private readonly ApplicationDbContext _context;

        public ReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostReserva(Reserva reserva)
        {
            // 1. Limpiamos el ID para que SQL lo genere solo
            reserva.ReservaID = 0;
            reserva.FechaReserva = DateTime.Now;

            // 2. Guardamos en la base de datos de la UDLA
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // En YapaFoodsF -> Controllers -> ReservasController.cs
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservasUsuario(int usuarioId)
        {
            return await _context.Reservas
                .Include(r => r.Oferta) 
                .Where(r => r.UsuarioID == usuarioId)
                .ToListAsync();
        }
    }
}   