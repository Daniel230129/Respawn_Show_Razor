using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProductoService _productoService;

        public List<Producto> ProductosDestacados { get; set; } = new();

        public IndexModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task OnGetAsync()
        {
            var todos = await _productoService.GetProductosAsync();
            ProductosDestacados = todos.Take(6).ToList();
        }
    }
}
