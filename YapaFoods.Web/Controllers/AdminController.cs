using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Models;
using YapaFoods.Web.Services;
using YapaFoodsF.Models;

namespace YapaFoods.Web.Controllers
{
    [Authorize(Roles = "1")]
    public class AdminController : Controller
    {
        private readonly ApiService _apiService;

        public AdminController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // Pantalla principal: Muestra Locales y Usuarios
        public async Task<IActionResult> Index()
        {
            var model = new AdminViewModel
            {
                Locales = await _apiService.GetLocalesAsync(),
                Usuarios = await _apiService.GetUsuariosAsync()
            };
            return View(model);
        }

        // --- GESTIÓN DE LOCALES ---

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Local local)
        {
            if (ModelState.IsValid)
            {
                var exito = await _apiService.CreateLocalAsync(local);
                if (exito) return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Error: La API no pudo guardar el local.");
            }
            return View(local);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _apiService.DeleteLocalAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var locales = await _apiService.GetLocalesAsync();
            var local = locales.FirstOrDefault(l => l.LocalID == id);
            if (local == null) return NotFound();
            return View(local);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Local local)
        {
            if (ModelState.IsValid)
            {
                var exito = await _apiService.UpdateLocalAsync(id, local);
                if (exito) return RedirectToAction(nameof(Index));
            }
            return View(local);
        }

        // --- GESTIÓN DE USUARIOS ---

        // ESTA ES LA PIEZA QUE FALTABA (GET): Muestra el formulario vacío para agregar usuario
        [HttpGet]
        public IActionResult CrearUsuario()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(YapaFoodsF.Models.Usuario usuario)
        {
            var exito = await _apiService.CreateUsuarioAsync(usuario);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "No se pudo crear el usuario. Revisa que el email no esté repetido.");
            return View(usuario);
        }

        public async Task<IActionResult> EditUsuario(int id)
        {
            var usuario = await _apiService.GetUsuarioByIdAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> EditUsuario(int id, Usuario usuario)
        {
            var exito = await _apiService.UpdateUsuarioAsync(id, usuario);
            if (exito) return RedirectToAction("Index");
            return View(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var exito = await _apiService.DeleteUsuarioAsync(id);
            if (exito) return RedirectToAction("Index");

            return Content("Error: No puedes borrar a un usuario que ya tiene reservas hechas.");
        }
    }
}