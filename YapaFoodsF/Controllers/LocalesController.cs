using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapaFoodsF.Data;
using YapaFoodsF.Models;

namespace YapaFoodsF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LocalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Locales (Para ver todos los locales en el mapa)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Local>>> GetLocales()
        {
            return await _context.Locales.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Local>> PostLocal(Local local)
        {
            // Agregamos el local al contexto de la base de datos
            _context.Locales.Add(local);

            // Guardamos los cambios físicamente en el SQL de la universidad
            await _context.SaveChangesAsync();

            // Devolvemos el local creado para confirmar que todo salió bien
            return Ok(local);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocal(int id)
        {
            var local = await _context.Locales.FindAsync(id);
            if (local == null)
            {
                return NotFound();
            }

            _context.Locales.Remove(local);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutLocal(int id, Local local)
        {
            if (id != local.LocalID) return BadRequest();

            _context.Entry(local).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
