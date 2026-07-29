namespace Respawn_Show_Razor.Models
{
    public class ItemCarrito
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public string UrlImagen { get; set; } = string.Empty;
        public bool EsOferta { get; set; } = false;
    }
}