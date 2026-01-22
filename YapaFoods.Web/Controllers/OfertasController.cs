using Microsoft.AspNetCore.Mvc;
using YapaFoods.Web.Services;
using YapaFoodsF.Models;

namespace YapaFoods.Web.Controllers;

public class OfertasController : Controller
{
    private readonly ApiService _apiService;

    // El constructor recibe el servicio que ya tenemos en la carpeta Services
    public OfertasController(ApiService apiService)
    {
        _apiService = apiService;
    }

    // Listado de ofertas
    public async Task<IActionResult> Index()
    {
        var ofertas = await _apiService.GetOfertasAsync();
        return View(ofertas);
    }

    // Vista para crear una nueva oferta
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Oferta oferta, IFormFile Imagen)
    {
        if (Imagen != null)
        {
            // Lógica para guardar la imagen localmente
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Imagen.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/ofertas", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Imagen.CopyToAsync(stream);
            }
            oferta.ImagenUrl = "/images/ofertas/" + fileName;
        }

        // Enviamos la oferta a la API usando el método que arreglamos
        var exito = await _apiService.CreateOfertaAsync(oferta);
        if (exito)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(oferta);
    }
}