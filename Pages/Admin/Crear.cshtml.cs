using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Respawn_Show_Razor.Models;
using Respawn_Show_Razor.Services;

namespace Respawn_Show_Razor.Pages.Admin
{
    public class CrearModel : PageModel
    {
        private readonly ProductoService _productoService;

        [BindProperty]
        public Producto Producto { get; set; } = new Producto();

        
        [BindProperty]
        public string? ImagenUrl { get; set; }

        public CrearModel(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            
            if (!string.IsNullOrEmpty(ImagenUrl))
            {
                Producto.Imagenes = new List<ImagenProducto> { new ImagenProducto { Url = ImagenUrl } };
            }

            await _productoService.CrearProductoAsync(Producto);
            return RedirectToPage("/Admin/Index");
        }
    }
}