using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Services;
using YapaFoodsF.Models;

public class HomeController : Controller
{
    private readonly ApiService _apiService;

    // Inyectamos el servicio para comunicarnos con la API
    public HomeController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        // Traemos todas las ofertas reales del SQL de la UDLA
        var ofertas = await _apiService.GetOfertasAsync();

        // Las mandamos a la vista Index.cshtml
        return View(ofertas);
    }
}