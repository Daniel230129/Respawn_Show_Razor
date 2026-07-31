using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;
using System.Security.Claims;

namespace Respawn_Show_Razor.Pages.MisPedidos
{
    public class IndexModel : PageModel
    {
        private readonly PedidoService _pedidoService;

        public List<Pedido> MisPedidos { get; set; } = new List<Pedido>();

        public IndexModel(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int usuarioId))
            {
                MisPedidos = await _pedidoService.GetPedidosPorUsuarioAsync(usuarioId);
            }

            return Page();
        }
    }
}