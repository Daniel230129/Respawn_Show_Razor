using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Catalogo
{
    public class IndexModel : PageModel
    {
        private readonly ProductoService _productoService;

        // Esta lista es la propiedad que enviaremos a la vista HTML[cite: 3]
        public List<Producto> Productos { get; set; } = new List<Producto>();

        // Inyectamos el servicio[cite: 3]
        public IndexModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        // Este método se ejecuta automáticamente al entrar a la página
        public async Task OnGetAsync()
        {
            Productos = await _productoService.GetProductosAsync();
        }
    }
}