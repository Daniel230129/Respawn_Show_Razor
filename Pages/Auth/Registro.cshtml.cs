using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using System.Text.Json;
using System.Text;

namespace Respawn_Show_Razor.Pages.Auth
{
    public class RegistroModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl;

        [BindProperty]
        public RegistroDTO RegistroData { get; set; } = new RegistroDTO();

        public RegistroModel(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // 1. Armamos el paquete EXACTAMENTE como lo pide tu Swagger
            var payload = new
            {
                id = 0, // El API lo pide aunque asigne uno nuevo
                nombre = RegistroData.Nombre,
                apellido = RegistroData.Apellido,
                correo = RegistroData.Correo,
                passwordHash = RegistroData.Password, // Aquí empatamos el nombre que pide el API
                direccionEnvio = "Sin especificar", // Como bien dijiste, lo rellenamos por defecto (o con null)
                rol = "Cliente" // Obligamos a que todo el que se registre por aquí sea cliente normal
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // 2. ¡Ojo a la ruta! Ahora dice "registrar" igual que en Swagger
            var response = await _httpClient.PostAsync($"{_baseUrl}/Usuarios/registrar", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["MensajeExito"] = "¡Cuenta creada con éxito! Ahora inicia sesión.";
                return RedirectToPage("/Auth/Login");
            }

            // Si sigue fallando, es probable que el correo ya exista en la base de datos
            ModelState.AddModelError(string.Empty, "Hubo un error al crear la cuenta. Intenta con otro correo.");
            return Page();
        }
    }
}