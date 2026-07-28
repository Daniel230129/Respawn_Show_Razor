using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;
using System.Security.Claims; // 🚀 Necesario para saber qué usuario está comprando

namespace Respawn_Show_Razor.Pages.Carrito
{
    public class IndexModel : PageModel
    {
        private readonly ProductoService _productoService;
        private readonly PedidoService _pedidoService; // 🚀 Agregamos el servicio de pedidos

        public IndexModel(ProductoService productoService, PedidoService pedidoService)
        {
            _productoService = productoService;
            _pedidoService = pedidoService;
        }

        public List<ItemCarrito> Carrito { get; set; } = new List<ItemCarrito>();
        public decimal Total { get; set; }

        public void OnGet()
        {
            Carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();
            Total = Carrito.Sum(item => item.Precio * item.Cantidad);
        }

        public IActionResult OnPostEliminar(int id)
        {
            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();
            var item = carrito.FirstOrDefault(i => i.ProductoId == id);

            if (item != null)
            {
                carrito.Remove(item);
                HttpContext.Session.Set("CarritoCompras", carrito);
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostActualizarCantidadAsync(int id, int cambio)
        {
            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();
            var item = carrito.FirstOrDefault(i => i.ProductoId == id);

            if (item != null)
            {
                int nuevaCantidad = item.Cantidad + cambio;

                if (cambio > 0)
                {
                    var producto = await _productoService.GetProductoByIdAsync(id);

                    if (producto != null && nuevaCantidad > producto.Stock)
                    {
                        TempData["ErrorStock"] = $"⚠️ ¡Límite alcanzado! Solo tenemos {producto.Stock} unidades de {producto.Nombre} en stock.";
                        return RedirectToPage();
                    }
                }

                item.Cantidad = nuevaCantidad;

                if (item.Cantidad <= 0)
                {
                    carrito.Remove(item);
                }

                HttpContext.Session.Set("CarritoCompras", carrito);
            }

            return RedirectToPage();
        }

        public IActionResult OnPostVaciar()
        {
            HttpContext.Session.Remove("CarritoCompras");
            return RedirectToPage();
        }

        // 🚀 NUEVO: EL GRAN BOTÓN DE COMPRAR
        public async Task<IActionResult> OnPostProcesarCompraAsync()
        {
            // Si no está logueado, redirigir al login
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                TempData["MensajeLogin"] = "⚠️ Debes iniciar sesión para procesar tu compra. ¡Tu carrito se guardará!";
                return RedirectToPage("/Auth/Login");
            }

            var carrito = HttpContext.Session.Get<List<ItemCarrito>>("CarritoCompras") ?? new List<ItemCarrito>();
            if (!carrito.Any()) return RedirectToPage();

            // 1. Buscamos el ID del usuario que inició sesión. (Si no hay sesión, asume el usuario 1 para no fallar)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int usuarioId = int.TryParse(userIdClaim, out int id) ? id : 1;

            // 2. Armamos el paquete EXACTO como lo pide tu Swagger
            var payload = new
            {
                pedido = new
                {
                    usuarioId = usuarioId,
                    fechaPedido = DateTime.UtcNow,
                    totalPagado = carrito.Sum(c => c.Precio * c.Cantidad),
                    estado = "En proceso"
                },
                carrito = carrito.Select(c => new
                {
                    productoId = c.ProductoId,
                    cantidad = c.Cantidad,
                    precioUnitario = c.Precio
                }).ToList()
            };

            // 3. Lo disparamos a tu API
            bool exito = await _pedidoService.ProcesarCompraAsync(payload);

            if (exito)
            {
                // Si la API dice "Todo nítido", vaciamos el carrito y mandamos mensaje
                HttpContext.Session.Remove("CarritoCompras");
                TempData["CompraExitosa"] = "🎮 ¡Compra procesada con éxito! Los juegos son tuyos.";
                return RedirectToPage("/Index"); // Te devuelve a la página de inicio
            }
            else
            {
                // Si la API falla (ej: falló el stock interno)
                TempData["ErrorStock"] = "❌ Hubo un problema al procesar la compra en el servidor. Intenta de nuevo.";
                return RedirectToPage();
            }
        }
    }
}