using Pedidos.Dtos;
using Pedidos.LogicaNegocio;
using Pedidos.Models;

namespace Pedidos.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoLogica _logica;
    private readonly IFacturacionLogica _facturacion;

    public PedidoService(IPedidoLogica logica, IFacturacionLogica facturacion)
    {
        _logica = logica;
        _facturacion = facturacion;
    }

    public async Task<IEnumerable<PedidoDto>> ObtenerTodosAsync(EstadoPedido? estado = null)
    {
        var entidades = await _logica.ObtenerTodosAsync(estado);
        return entidades.Select(MapearADto);
    }

    public async Task<PedidoDto?> ObtenerPorIdAsync(int id)
    {
        var entidad = await _logica.ObtenerPorIdAsync(id);
        return entidad is null ? null : MapearADto(entidad);
    }

    public async Task<PedidoDto> CrearAsync(CrearPedidoDto dto)
    {
        var entidad = new Pedido
        {
            ClienteId       = dto.ClienteId,
            CodigoDescuento = dto.CodigoDescuento,
            Lineas          = dto.Lineas
                .Select(l => new LineaPedido { ProductoId = l.ProductoId, Cantidad = l.Cantidad })
                .ToList()
        };
        var creado = await _logica.CrearAsync(entidad);
        return MapearADto(creado);
    }

    public async Task<PedidoDto?> ConfirmarAsync(int id)
    {
        var resultado = await _logica.ConfirmarAsync(id);
        return resultado is null ? null : MapearADto(resultado);
    }

    public async Task<PedidoDto?> EnviarAsync(int id)
    {
        var resultado = await _logica.EnviarAsync(id);
        return resultado is null ? null : MapearADto(resultado);
    }

    public async Task<PedidoDto?> EntregarAsync(int id)
    {
        var resultado = await _logica.EntregarAsync(id);
        return resultado is null ? null : MapearADto(resultado);
    }

    public async Task<PedidoDto?> DevolverAsync(int id, DevolverPedidoDto dto)
    {
        var resultado = await _logica.DevolverAsync(id, dto.Motivo);
        return resultado is null ? null : MapearADto(resultado);
    }

    public async Task<PedidoDto?> CancelarAsync(int id, CancelarPedidoDto dto)
    {
        var resultado = await _logica.CancelarAsync(id, dto.Motivo);
        return resultado is null ? null : MapearADto(resultado);
    }

    public async Task<IEnumerable<FacturaDto>?> ObtenerFacturasAsync(int id)
    {
        if (await _logica.ObtenerPorIdAsync(id) is null)
            return null;

        var facturas = await _facturacion.ObtenerPorPedidoAsync(id);
        return facturas.Select(f => new FacturaDto
        {
            Id           = f.Id,
            Serie        = f.Serie,
            Numero       = f.Numero,
            FechaEmision = f.FechaEmision,
            Importe      = f.Importe
        });
    }

    private static PedidoDto MapearADto(Pedido entidad) => new()
    {
        Id                = entidad.Id,
        ClienteId         = entidad.ClienteId,
        ClienteNombre     = entidad.Cliente?.Nombre ?? string.Empty,
        FechaCreacion     = entidad.FechaCreacion,
        Estado            = entidad.Estado,
        CodigoDescuento   = entidad.CodigoDescuento,
        Total             = entidad.Total,
        FechaConfirmacion = entidad.FechaConfirmacion,
        FechaEnvio        = entidad.FechaEnvio,
        FechaEntrega      = entidad.FechaEntrega,
        FechaDevolucion   = entidad.FechaDevolucion,
        MotivoDevolucion  = entidad.MotivoDevolucion,
        FechaCancelacion  = entidad.FechaCancelacion,
        MotivoCancelacion = entidad.MotivoCancelacion,
        Lineas            = entidad.Lineas.Select(l => new LineaPedidoDto
        {
            ProductoId     = l.ProductoId,
            ProductoNombre = l.Producto?.Nombre ?? string.Empty,
            Cantidad       = l.Cantidad,
            PrecioUnitario = l.PrecioUnitario
        }).ToList()
    };
}
