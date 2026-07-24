using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Admin
{
    public class EditarModel : PageModel
    {
        private readonly ProductoService _productoService;

        [BindProperty]
        public Producto Producto { get; set; } = default!;

        [BindProperty]
        public string? ImagenUrl { get; set; }

        public EditarModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        // Cargar los datos existentes
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var producto = await _productoService.GetProductoByIdAsync(id);
            if (producto == null) return RedirectToPage("/Admin/Index");

            Producto = producto;
            ImagenUrl = producto.Imagenes?.FirstOrDefault()?.Url;
            return Page();
        }

        // Guardar los cambios
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            if (!string.IsNullOrEmpty(ImagenUrl))
            {
                Producto.Imagenes = new List<ImagenProducto> { new ImagenProducto { Url = ImagenUrl } };
            }

            await _productoService.ActualizarProductoAsync(Producto.Id, Producto);
            return RedirectToPage("/Admin/Index");
        }
    }
}