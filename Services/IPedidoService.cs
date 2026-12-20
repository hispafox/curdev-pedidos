using Pedidos.Dtos;
using Pedidos.Models;

namespace Pedidos.Services;

public interface IPedidoService
{
    Task<IEnumerable<PedidoDto>> ObtenerTodosAsync(EstadoPedido? estado = null);
    Task<PedidoDto?> ObtenerPorIdAsync(int id);
    Task<PedidoDto> CrearAsync(CrearPedidoDto dto);
    Task<PedidoDto?> ConfirmarAsync(int id);
    Task<PedidoDto?> EnviarAsync(int id);
    Task<PedidoDto?> EntregarAsync(int id);
    Task<PedidoDto?> DevolverAsync(int id, DevolverPedidoDto dto);
    Task<PedidoDto?> CancelarAsync(int id, CancelarPedidoDto dto);
    Task<IEnumerable<FacturaDto>?> ObtenerFacturasAsync(int id);
}
