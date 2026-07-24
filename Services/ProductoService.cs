using System.Text.Json;
using Respawn_Show_Razor.Models;

namespace Respawn_Show_Razor.Services
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl;

        public ProductoService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Productos");

            if (!response.IsSuccessStatusCode)
                return new List<Producto>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<Producto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Producto>();
        }

        // Método para buscar 1 solo producto
        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Productos/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Producto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Método para guardar los cambios
        public async Task<bool> ActualizarProductoAsync(int id, Producto producto)
        {
            var json = JsonSerializer.Serialize(producto);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Asumiendo que tu API usa PUT para actualizar
            var response = await _httpClient.PutAsync($"{_baseUrl}/Productos/{id}", content);
            return response.IsSuccessStatusCode;
        }

        // Método para CREAR un nuevo producto
        public async Task<bool> CrearProductoAsync(Producto producto)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(producto);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/Productos", content);
            return response.IsSuccessStatusCode;
        }

        // Método para BORRAR un producto
        public async Task<bool> EliminarProductoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Productos/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}