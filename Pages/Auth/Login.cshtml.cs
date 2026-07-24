using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using System.Text.Json;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace Respawn_Show_Razor.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl;

        [BindProperty]
        public LoginDTO LoginData { get; set; } = new LoginDTO();

        // Clase pequeñita para atrapar la respuesta de la API
        public class LoginResponse { public string Token { get; set; } = string.Empty; }

        public LoginModel(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // 1. Convertimos el correo y password a JSON
            var jsonContent = JsonSerializer.Serialize(LoginData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // 2. Mandamos la petición POST a tu API
            var response = await _httpClient.PostAsync($"{_baseUrl}/Usuarios/login", content);

            if (response.IsSuccessStatusCode)
            {
                // 3. Atrapamos el Token
                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<LoginResponse>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    // 4. Abrimos el JWT para leer qué tiene adentro (Rol, Nombre, etc.)
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(result.Token);

                    // 5. Creamos la "Identidad" para la Cookie usando los datos del Token
                    var claimsIdentity = new ClaimsIdentity(jwtToken.Claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    // (Opcional pero recomendado) Guardamos el token mismo en la cookie por si lo necesitamos después
                    claimsIdentity.AddClaim(new Claim("jwt_token", result.Token));

                    // 6. Iniciamos la sesión oficial en Razor Pages
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        new AuthenticationProperties { IsPersistent = true });

                    // 7. Redirigimos según el rol
                    var rol = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;

                    if (rol == "Administrador" || rol == "Admin")
                        return RedirectToPage("/Admin/Index"); // Si es el jefe, al panel
                    else
                        return RedirectToPage("/Index"); // Si es cliente, a la tienda
                }
            }

            // Si llegamos aquí, la contraseña era incorrecta o falló la API
            ModelState.AddModelError(string.Empty, "⚠️ Correo o contraseña incorrectos.");
            return Page();
        }
    }
}