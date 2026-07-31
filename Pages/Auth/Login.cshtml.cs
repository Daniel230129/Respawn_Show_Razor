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

            var jsonContent = JsonSerializer.Serialize(LoginData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/Usuarios/login", content);

            if (response.IsSuccessStatusCode)
            {
                
                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<LoginResponse>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                 
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(result.Token);

                    
                    var claimsIdentity = new ClaimsIdentity(jwtToken.Claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    
                    claimsIdentity.AddClaim(new Claim("jwt_token", result.Token));

                    
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        new AuthenticationProperties { IsPersistent = true });

                    
                    var rol = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;

                    if (rol == "Administrador" || rol == "Admin")
                        return RedirectToPage("/Admin/Index");
                    else
                        return RedirectToPage("/Index");
                }
            }

            
            ModelState.AddModelError(string.Empty, "⚠️ Correo o contraseña incorrectos.");
            return Page();
        }
    }
}