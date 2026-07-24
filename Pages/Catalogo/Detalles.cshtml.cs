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

        public DetallesModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Buscamos el producto en la API
            Producto = await _productoService.GetProductoByIdAsync(id);

            // Si el cliente pone un ID que no existe, lo devolvemos al catálogo
            if (Producto == null) return RedirectToPage("/Catalogo/Index");

            return Page();
        }

        // Este método atrapará el botón de "Añadir al Carrito" (Lo conectaremos en la Fase 3)
        public async Task<IActionResult> OnPostAgregarAlCarritoAsync(int productoId, int cantidad)
        {
            // 1. Buscamos el producto real en la API para saber cuánto cuesta y su foto
            var producto = await _productoService.GetProductoByIdAsync(productoId);
            if (producto == null) return RedirectToPage("/Catalogo/Index");

            // 2. Leemos si ya había algo en el carrito
            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();

            // 3. Revisamos si el juego ya estaba en el carrito
            var itemExistente = carrito.FirstOrDefault(i => i.ProductoId == productoId);

            if (itemExistente != null)
            {
                // Si ya estaba, solo le sumamos la cantidad
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                // Si es nuevo, lo agregamos a la lista
                carrito.Add(new ItemCarrito
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre ?? "Juego",
                    Precio = producto.Precio,
                    Cantidad = cantidad,
                    UrlImagen = producto.Imagenes?.FirstOrDefault()?.Url ?? ""
                });
            }

            // 4. Guardamos la lista actualizada en la memoria temporal
            HttpContext.Session.Set("CarritoCompras", carrito);

            // Mensaje verde flotante y devolvemos al usuario
            TempData["Mensaje"] = $"🛒 Se añadió {producto.Nombre} al carrito.";
            return RedirectToPage("/Catalogo/Detalles", new { id = productoId });
        }
    }
}