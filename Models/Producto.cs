using System.Text.Json.Serialization;

namespace Respawn_Show_Razor.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? Genero { get; set; }
        
        [JsonPropertyName("requisitosSistema")]
        public string? Requisitos { get; set; }
        public List<ImagenProducto>? Imagenes { get; set; }

        public bool EsDigital { get; set; }

        public int CategoriaId { get; set; }
        public CategoriaProducto? Categoria { get; set; }
    }

    public class ImagenProducto
    {
        public string? Url { get; set; }
    }

    public class CategoriaProducto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
    }
}