using Pedidos.Models;

namespace Pedidos.LogicaNegocio;

public interface IFacturacionLogica
{
    Task<Factura> EmitirAsync(Pedido pedido);
    Task<Factura> EmitirRectificativaAsync(Pedido pedido);
    Task<IEnumerable<Factura>> ObtenerPorPedidoAsync(int pedidoId);
}
