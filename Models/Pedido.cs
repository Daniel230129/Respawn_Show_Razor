namespace Respawn_Show_Razor.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public DateTime FechaPedido { get; set; }
        public decimal TotalPagado { get; set; }
        public string? Estado { get; set; }

        public UsuarioPedido? Usuario { get; set; }

        public List<DetallePedido>? Detalles { get; set; }
    }

    public class UsuarioPedido
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
    }

    public class DetallePedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}