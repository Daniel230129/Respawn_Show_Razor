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

            var payload = new
            {
                id = 0,
                nombre = RegistroData.Nombre,
                apellido = RegistroData.Apellido,
                correo = RegistroData.Correo,
                passwordHash = RegistroData.Password,
                direccionEnvio = "Sin especificar",
                rol = "Cliente"
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");


            var response = await _httpClient.PostAsync($"{_baseUrl}/Usuarios/registrar", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["MensajeExito"] = "¡Cuenta creada con éxito! Ahora inicia sesión.";
                return RedirectToPage("/Auth/Login");
            }


            ModelState.AddModelError(string.Empty, "Hubo un error al crear la cuenta. Intenta con otro correo.");
            return Page();
        }
    }
}