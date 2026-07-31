using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Admin
{
    public class PedidosModel : PageModel
    {
        private readonly PedidoService _pedidoService;

        public List<Pedido> Pedidos { get; set; } = new List<Pedido>();

        public PedidosModel(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        public async Task OnGetAsync()
        {
            Pedidos = await _pedidoService.GetPedidosAsync();
        }

        public async Task<IActionResult> OnPostCambiarEstadoAsync(int pedidoId, string nuevoEstado)
        {
            await _pedidoService.ActualizarEstadoAsync(pedidoId, nuevoEstado);
            TempData["MensajeAdmin"] = $"✅ Pedido #{pedidoId:D5} actualizado a: {nuevoEstado}";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEliminarPedidoAsync(int pedidoId)
        {
            bool ok = await _pedidoService.EliminarPedidoAsync(pedidoId);
            TempData["MensajeAdmin"] = ok
                ? $"🗑️ Pedido #{pedidoId:D5} eliminado correctamente."
                : $"❌ No se pudo eliminar el pedido #{pedidoId:D5}. Intenta de nuevo.";
            return RedirectToPage();
        }
    }
}