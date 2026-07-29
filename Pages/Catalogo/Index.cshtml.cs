using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;
using System.Globalization;

namespace Respawn_Show_Razor.Pages.Catalogo
{
    [IgnoreAntiforgeryToken]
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

        public IActionResult OnPostAgregarAlCarrito(int productoId, string nombre, string precio, string urlImagen)
        {
            if (!decimal.TryParse(precio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precioDecimal))
                return new JsonResult(new { success = false, mensaje = "Precio inválido" });

            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();

            var itemExistente = carrito.FirstOrDefault(i => i.ProductoId == productoId && !i.EsOferta);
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
                    Precio = precioDecimal,
                    Cantidad = 1,
                    UrlImagen = urlImagen,
                    EsOferta = false
                });
            }

            HttpContext.Session.Set("CarritoCompras", carrito);

            return new JsonResult(new { success = true, total = carrito.Sum(i => i.Cantidad) });
        }
    }
}