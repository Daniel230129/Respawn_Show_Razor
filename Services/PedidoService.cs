using System.Text.Json;
using System.Text;
using Respawn_Show_Razor.Models;

namespace Respawn_Show_Razor.Services
{
    public class PedidoService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl;

        public PedidoService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        // 1. PARA EL ADMIN: Trae todos los pedidos de la tienda
        public async Task<List<Pedido>> GetPedidosAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Pedidos");
            if (!response.IsSuccessStatusCode) return new List<Pedido>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Pedido>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Pedido>();
        }

        // 2. PARA EL ADMIN: Actualiza si un pedido está completado o pendiente
        public async Task<bool> ActualizarEstadoAsync(int id, string nuevoEstado)
        {
            var body = new { estado = nuevoEstado };
            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_baseUrl}/Pedidos/{id}/estado", content);
            return response.IsSuccessStatusCode;
        }

        // 3. PARA EL CARRITO: Dispara la compra a la base de datos
        public async Task<bool> ProcesarCompraAsync(object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/Pedidos/procesar", content);
            return response.IsSuccessStatusCode;
        }

        // 4. PARA EL CLIENTE: Trae solo los pedidos de su historial (Llama al endpoint correcto)
        public async Task<List<Pedido>> GetPedidosPorUsuarioAsync(int usuarioId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Pedidos/usuario/{usuarioId}");
            if (!response.IsSuccessStatusCode) return new List<Pedido>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Pedido>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Pedido>();
        }

        // 5. PARA EL ADMIN: Eliminar un pedido
        public async Task<bool> EliminarPedidoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Pedidos/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}