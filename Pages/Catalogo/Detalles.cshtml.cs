using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Catalogo
{
    public class DetallesModel : PageModel
    {
        private readonly ProductoService _productoService;

        public Producto? Producto { get; set; }
        public bool EsOfertaFlash { get; set; }
        public decimal PrecioConDescuento { get; set; }
        public decimal PrecioOriginal { get; set; }

        public DetallesModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task<IActionResult> OnGetAsync(int id, bool oferta = false)
        {
            Producto = await _productoService.GetProductoByIdAsync(id);

            if (Producto == null) return RedirectToPage("/Catalogo/Index");

            EsOfertaFlash = oferta;

            if (EsOfertaFlash)
            {
                PrecioOriginal = Producto.Precio;
                PrecioConDescuento = Math.Round(Producto.Precio * 0.60m, 2);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAgregarAlCarritoAsync(int productoId, int cantidad, bool esOferta, decimal precioOferta)
        {
            var producto = await _productoService.GetProductoByIdAsync(productoId);
            if (producto == null) return RedirectToPage("/Catalogo/Index");

            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();

            decimal precioFinal = esOferta ? precioOferta : producto.Precio;

            var itemExistente = carrito.FirstOrDefault(i => i.ProductoId == productoId && i.EsOferta == esOferta);

            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                carrito.Add(new ItemCarrito
                {
                    ProductoId = producto.Id,
                    Nombre = esOferta ? $"{producto.Nombre} ⚡ -40%" : (producto.Nombre ?? "Juego"),
                    Precio = precioFinal,
                    Cantidad = cantidad,
                    UrlImagen = producto.Imagenes?.FirstOrDefault()?.Url ?? "",
                    EsOferta = esOferta
                });
            }

            HttpContext.Session.Set("CarritoCompras", carrito);

            string etiqueta = esOferta ? "⚡ FLASH -40%" : "";
            TempData["Mensaje"] = $"🛒 Se añadió {producto.Nombre} {etiqueta} al carrito.";

            return RedirectToPage("/Catalogo/Detalles", new { id = productoId, oferta = esOferta });
        }
    }
}