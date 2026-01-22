using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Services;
using YapaFoodsF.Models;

namespace YapaFoods.Web.Controllers
{
    [Authorize(Roles = "2")]
    public class LocalController : Controller
    {
        private readonly ApiService _apiService;

        public LocalController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Llama al servicio que ya debe tener GetOfertasAsync
            var ofertas = await _apiService.GetOfertasAsync();

            // Filtramos para tu local (ID 2 según tu SQL)
            var misOfertas = ofertas.Where(o => o.LocalID == 2).ToList();

            return View(misOfertas);
        }
    }
}