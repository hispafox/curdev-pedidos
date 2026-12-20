using Pedidos.Models;

namespace Pedidos.LogicaNegocio;

public interface IPedidoLogica
{
    Task<IEnumerable<Pedido>> ObtenerTodosAsync(EstadoPedido? estado = null);
    Task<Pedido?> ObtenerPorIdAsync(int id);
    Task<Pedido> CrearAsync(Pedido pedido);
    Task<Pedido?> ConfirmarAsync(int id);
    Task<Pedido?> EnviarAsync(int id);
    Task<Pedido?> EntregarAsync(int id);
    Task<Pedido?> DevolverAsync(int id, string motivo);
    Task<Pedido?> CancelarAsync(int id, string motivo);
}
