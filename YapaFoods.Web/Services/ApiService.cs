using System.Net.Http.Json;
using YapaFoodsF.Models;
using YapaFoods.Web.Models;

namespace YapaFoods.Web.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://localhost:7163/");
    }

    // --- MÉTODOS DE LOCALES ---
    public async Task<List<Local>> GetLocalesAsync() =>
        await _httpClient.GetFromJsonAsync<List<Local>>("api/Locales") ?? new List<Local>();

    public async Task<bool> CreateLocalAsync(Local local) =>
        (await _httpClient.PostAsJsonAsync("api/Locales", local)).IsSuccessStatusCode;

    public async Task<bool> UpdateLocalAsync(int id, Local local) =>
        (await _httpClient.PutAsJsonAsync($"api/Locales/{id}", local)).IsSuccessStatusCode;

    public async Task<bool> DeleteLocalAsync(int id) =>
        (await _httpClient.DeleteAsync($"api/Locales/{id}")).IsSuccessStatusCode;

    // --- MÉTODOS DE OFERTAS ---
    public async Task<List<Oferta>> GetOfertasAsync() =>
        await _httpClient.GetFromJsonAsync<List<Oferta>>("api/Ofertas") ?? new List<Oferta>();

    public async Task<bool> CreateOfertaAsync(Oferta oferta) =>
        (await _httpClient.PostAsJsonAsync("api/Ofertas", oferta)).IsSuccessStatusCode;

    // --- MÉTODOS DE RESERVAS ---
    public async Task<bool> CrearReservaAsync(YapaFoods.Web.Models.Reserva reserva) =>
        (await _httpClient.PostAsJsonAsync("api/Reservas", reserva)).IsSuccessStatusCode;

    public async Task<List<YapaFoods.Web.Models.Reserva>> GetReservasByUsuarioAsync(int usuarioId)
    {
        var response = await _httpClient.GetAsync($"api/Reservas/usuario/{usuarioId}");
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<List<YapaFoods.Web.Models.Reserva>>() ?? new List<YapaFoods.Web.Models.Reserva>()
            : new List<YapaFoods.Web.Models.Reserva>();
    }

    // --- GESTIÓN DE USUARIOS ---
    public async Task<Usuario?> ValidarUsuario(string email, string password)
    {
        var usuarios = await _httpClient.GetFromJsonAsync<List<Usuario>>("api/Usuarios");
        return usuarios?.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
    }

    public async Task<List<Usuario>> GetUsuariosAsync() =>
        await _httpClient.GetFromJsonAsync<List<Usuario>>("api/Usuarios") ?? new List<Usuario>();

    public async Task<Usuario?> GetUsuarioByIdAsync(int id) =>
        await _httpClient.GetFromJsonAsync<Usuario>($"api/Usuarios/{id}");

    public async Task<bool> CreateUsuarioAsync(Usuario usuario) =>
        (await _httpClient.PostAsJsonAsync("api/Usuarios", usuario)).IsSuccessStatusCode;

    public async Task<bool> UpdateUsuarioAsync(int id, Usuario usuario) =>
        (await _httpClient.PutAsJsonAsync($"api/Usuarios/{id}", usuario)).IsSuccessStatusCode;

    public async Task<bool> DeleteUsuarioAsync(int id) =>
        (await _httpClient.DeleteAsync($"api/Usuarios/{id}")).IsSuccessStatusCode;
}