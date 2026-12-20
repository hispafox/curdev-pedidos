using System.ComponentModel.DataAnnotations;
using Pedidos.Models;

namespace Pedidos.Dtos;

// DTO de entrada para una línea de un pedido nuevo
public class CrearLineaPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio")]
    public int ProductoId { get; set; }

    [Range(1, 1000, ErrorMessage = "La cantidad tiene que estar entre 1 y 1000")]
    public int Cantidad { get; set; }
}

// DTO de entrada para crear un pedido
public class CrearPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El cliente es obligatorio")]
    public int ClienteId { get; set; }

    [MaxLength(30, ErrorMessage = "El código de descuento no puede superar 30 caracteres")]
    public string? CodigoDescuento { get; set; }

    [MinLength(1, ErrorMessage = "El pedido necesita al menos una línea")]
    public List<CrearLineaPedidoDto> Lineas { get; set; } = new();
}

// DTO de entrada para devolver un pedido
public class DevolverPedidoDto
{
    [Required(ErrorMessage = "El motivo de la devolución es obligatorio")]
    [MaxLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres")]
    public string Motivo { get; set; } = string.Empty;
}

// DTO de entrada para cancelar un pedido
public class CancelarPedidoDto
{
    [Required(ErrorMessage = "El motivo de la cancelación es obligatorio")]
    [MaxLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres")]
    public string Motivo { get; set; } = string.Empty;
}

// DTO de salida de una línea
public class LineaPedidoDto
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}

// DTO de salida (respuesta)
public class PedidoDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public EstadoPedido Estado { get; set; }
    public string? CodigoDescuento { get; set; }
    public decimal? Total { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public DateTime? FechaEnvio { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public string? MotivoDevolucion { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    public string? MotivoCancelacion { get; set; }
    public List<LineaPedidoDto> Lineas { get; set; } = new();
}

// DTO de salida de una factura del pedido
public class FacturaDto
{
    public int Id { get; set; }
    public string Serie { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public decimal Importe { get; set; }
}
