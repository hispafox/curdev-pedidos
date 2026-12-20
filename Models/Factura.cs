namespace Pedidos.Models;

public class Factura
{
    public int Id { get; set; }
    public int PedidoId { get; set; }

    // "F" para las facturas y "R" para las rectificativas
    public string Serie { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public decimal Importe { get; set; }
}
