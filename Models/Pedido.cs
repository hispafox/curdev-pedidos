namespace Pedidos.Models;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public DateTime FechaCreacion { get; set; }
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public string? CodigoDescuento { get; set; }

    // Se calcula al confirmar, con el módulo de tarifas
    public decimal? Total { get; set; }

    public DateTime? FechaConfirmacion { get; set; }
    public DateTime? FechaEnvio { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public string? MotivoDevolucion { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    public string? MotivoCancelacion { get; set; }

    public List<LineaPedido> Lineas { get; set; } = new();
}

public class LineaPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }

    // El precio del producto en el momento de hacer el pedido
    public decimal PrecioUnitario { get; set; }
}

public enum EstadoPedido
{
    Pendiente,
    Confirmado,
    Enviado,
    Entregado,
    Devuelto,
    Cancelado
}
