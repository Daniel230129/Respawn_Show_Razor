using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ProductoService _productoService;

        public List<Producto> Productos { get; set; } = new List<Producto>();

        public IndexModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        // Carga la tabla con los juegos
        public async Task OnGetAsync()
        {
            Productos = await _productoService.GetProductosAsync();
        }

        // Se ejecuta cuando el admin presiona "Borrar" en algún juego
        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            await _productoService.EliminarProductoAsync(id);
            return RedirectToPage(); // Recarga la tabla para ver que se borró
        }
    }
}