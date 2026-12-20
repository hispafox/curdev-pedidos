using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.LogicaNegocio;

// Módulo de facturación. La factura se añade al contexto y la guarda quien la pide,
// en el mismo SaveChanges que el cambio del pedido.
public class FacturacionLogica : IFacturacionLogica
{
    private readonly AppDbContext _contexto;
    private readonly TimeProvider _reloj;

    public FacturacionLogica(AppDbContext contexto, TimeProvider reloj)
    {
        _contexto = contexto;
        _reloj = reloj;
    }

    public Task<Factura> EmitirAsync(Pedido pedido)
        => CrearAsync(pedido, "F", pedido.Total ?? 0);

    public Task<Factura> EmitirRectificativaAsync(Pedido pedido)
        => CrearAsync(pedido, "R", -(pedido.Total ?? 0));

    public async Task<IEnumerable<Factura>> ObtenerPorPedidoAsync(int pedidoId)
        => await _contexto.Facturas
            .Where(f => f.PedidoId == pedidoId)
            .OrderBy(f => f.Id)
            .ToListAsync();

    private async Task<Factura> CrearAsync(Pedido pedido, string serie, decimal importe)
    {
        var emitidas = await _contexto.Facturas.CountAsync(f => f.Serie == serie);

        var factura = new Factura
        {
            PedidoId     = pedido.Id,
            Serie        = serie,
            Numero       = $"{serie}-{emitidas + 1:0000}",
            FechaEmision = _reloj.GetUtcNow().UtcDateTime,
            Importe      = importe
        };

        _contexto.Facturas.Add(factura);
        return factura;
    }
}
