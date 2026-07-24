namespace Respawn_Show_Razor.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        // 🚀 AQUÍ ESTÁ LA LÍNEA QUE FALTABA:
        public int UsuarioId { get; set; }

        public DateTime FechaPedido { get; set; }
        public decimal TotalPagado { get; set; }
        public string? Estado { get; set; }

        // El cliente viene como un objeto anidado
        public UsuarioPedido? Usuario { get; set; }

        // La lista de juegos que compró en este pedido
        public List<DetallePedido>? Detalles { get; set; }
    }

    // Sub-clase para leer los datos del cliente
    public class UsuarioPedido
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
    }

    // La estructura de cada juego dentro del pedido
    public class DetallePedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }

        // La información del juego
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}