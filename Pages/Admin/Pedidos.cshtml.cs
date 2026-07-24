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
            return RedirectToPage();
        }
    }
}