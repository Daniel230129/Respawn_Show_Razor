using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Catalogo
{
    [IgnoreAntiforgeryToken]  // Permite llamadas AJAX sin token en este handler
    public class IndexModel : PageModel
    {
        private readonly ProductoService _productoService;

        public List<Producto> Productos { get; set; } = new List<Producto>();

        public IndexModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task OnGetAsync()
        {
            Productos = await _productoService.GetProductosAsync();
        }

        // Handler para agregar al carrito desde el catálogo
        public IActionResult OnPostAgregarAlCarrito(int productoId, string nombre, decimal precio, string urlImagen)
        {
            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();

            var itemExistente = carrito.FirstOrDefault(i => i.ProductoId == productoId);
            if (itemExistente != null)
            {
                itemExistente.Cantidad++;
            }
            else
            {
                carrito.Add(new ItemCarrito
                {
                    ProductoId = productoId,
                    Nombre = nombre,
                    Precio = precio,
                    Cantidad = 1,
                    UrlImagen = urlImagen
                });
            }

            HttpContext.Session.Set("CarritoCompras", carrito);

            // Devuelve JSON para que el JS pueda mostrar la animación
            return new JsonResult(new { success = true, total = carrito.Sum(i => i.Cantidad) });
        }
    }
}