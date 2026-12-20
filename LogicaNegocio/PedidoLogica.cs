using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;
using Pedidos.Tarifas;

namespace Pedidos.LogicaNegocio;

public class PedidoLogica : IPedidoLogica
{
    private const int DiasParaDevolver = 30;

    private readonly AppDbContext _contexto;
    private readonly IFacturacionLogica _facturacion;
    private readonly TimeProvider _reloj;

    public PedidoLogica(AppDbContext contexto, IFacturacionLogica facturacion, TimeProvider reloj)
    {
        _contexto = contexto;
        _facturacion = facturacion;
        _reloj = reloj;
    }

    public async Task<IEnumerable<Pedido>> ObtenerTodosAsync(EstadoPedido? estado = null)
    {
        var consulta = PedidosConDetalle();

        if (estado.HasValue)
            consulta = consulta.Where(p => p.Estado == estado.Value);

        return await consulta.OrderByDescending(p => p.Id).ToListAsync();
    }

    public async Task<Pedido?> ObtenerPorIdAsync(int id)
        => await PedidosConDetalle().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pedido> CrearAsync(Pedido pedido)
    {
        if (!await _contexto.Clientes.AnyAsync(c => c.Id == pedido.ClienteId))
            throw new ReglaNegocioException($"No existe el cliente {pedido.ClienteId}.");

        foreach (var linea in pedido.Lineas)
        {
            var producto = await _contexto.Productos.FindAsync(linea.ProductoId);
            if (producto is null || !producto.Activo)
                throw new ReglaNegocioException($"El producto {linea.ProductoId} no existe o no está a la venta.");

            linea.PrecioUnitario = producto.Precio;
        }

        pedido.Estado = EstadoPedido.Pendiente;
        pedido.FechaCreacion = Ahora();
        _contexto.Pedidos.Add(pedido);
        await _contexto.SaveChangesAsync();

        return (await ObtenerPorIdAsync(pedido.Id))!;
    }

    public async Task<Pedido?> ConfirmarAsync(int id)
    {
        var pedido = await ObtenerPorIdAsync(id);
        if (pedido is null)
            return null;

        if (pedido.Estado != EstadoPedido.Pendiente)
            throw new ReglaNegocioException("Solo se pueden confirmar pedidos pendientes.");

        decimal porcentaje = 0;
        if (!string.IsNullOrEmpty(pedido.CodigoDescuento))
        {
            // Los códigos se guardan en mayúsculas y el cliente puede escribirlos como quiera (RN-13)
            var codigo = pedido.CodigoDescuento.ToUpperInvariant();
            var descuento = await _contexto.Descuentos.SingleAsync(d => d.Codigo == codigo);
            porcentaje = descuento.Porcentaje;
        }

        pedido.Total = CalculadoraTarifas.CalcularTotal(pedido, porcentaje);
        pedido.Estado = EstadoPedido.Confirmado;
        pedido.FechaConfirmacion = Ahora();
        await _facturacion.EmitirAsync(pedido);

        await _contexto.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> EnviarAsync(int id)
    {
        var pedido = await ObtenerPorIdAsync(id);
        if (pedido is null)
            return null;

        if (pedido.Estado != EstadoPedido.Confirmado)
            throw new ReglaNegocioException("Solo se pueden enviar pedidos confirmados.");

        pedido.Estado = EstadoPedido.Enviado;
        pedido.FechaEnvio = Ahora();

        await _contexto.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> EntregarAsync(int id)
    {
        var pedido = await ObtenerPorIdAsync(id);
        if (pedido is null)
            return null;

        if (pedido.Estado != EstadoPedido.Enviado)
            throw new ReglaNegocioException("Solo se pueden entregar pedidos enviados.");

        pedido.Estado = EstadoPedido.Entregado;
        pedido.FechaEntrega = Ahora();

        await _contexto.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> DevolverAsync(int id, string motivo)
    {
        var pedido = await ObtenerPorIdAsync(id);
        if (pedido is null)
            return null;

        if (pedido.Estado != EstadoPedido.Entregado)
            throw new ReglaNegocioException("Solo se pueden devolver pedidos entregados.");

        if (pedido.FechaEntrega!.Value.AddDays(DiasParaDevolver) < Ahora())
            throw new ReglaNegocioException($"El plazo de devolución es de {DiasParaDevolver} días desde la entrega.");

        pedido.Estado = EstadoPedido.Devuelto;
        pedido.FechaDevolucion = Ahora();
        pedido.MotivoDevolucion = motivo;
        await _facturacion.EmitirRectificativaAsync(pedido);

        await _contexto.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido?> CancelarAsync(int id, string motivo)
    {
        var pedido = await ObtenerPorIdAsync(id);
        if (pedido is null)
            return null;

        if (pedido.Estado is not (EstadoPedido.Pendiente or EstadoPedido.Confirmado))
            throw new ReglaNegocioException("Solo se pueden cancelar pedidos pendientes o confirmados.");

        // Un pedido confirmado ya tiene factura: se anula con su rectificativa
        if (pedido.Estado == EstadoPedido.Confirmado)
            await _facturacion.EmitirRectificativaAsync(pedido);

        pedido.Estado = EstadoPedido.Cancelado;
        pedido.FechaCancelacion = Ahora();
        pedido.MotivoCancelacion = motivo;

        await _contexto.SaveChangesAsync();
        return pedido;
    }

    private IQueryable<Pedido> PedidosConDetalle()
        => _contexto.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Lineas)
                .ThenInclude(l => l.Producto);

    private DateTime Ahora() => _reloj.GetUtcNow().UtcDateTime;
}
