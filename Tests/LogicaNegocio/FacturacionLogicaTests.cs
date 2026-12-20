using Pedidos.LogicaNegocio;
using Pedidos.Models;
using Pedidos.Tests.Apoyo;
using static Pedidos.Tests.Apoyo.BaseDatosPruebas;

namespace Pedidos.Tests.LogicaNegocio;

public class FacturacionLogicaTests
{
    [Fact]
    public async Task EmitirAsync_NumeraLasFacturasSeguidas()
    {
        await using var contexto = CrearContexto();
        var facturacion = new FacturacionLogica(contexto, new RelojFijo(Ahora));
        var primero = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);
        var segundo = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);

        var primera = await facturacion.EmitirAsync(primero);
        await contexto.SaveChangesAsync();
        var segunda = await facturacion.EmitirAsync(segundo);

        Assert.Equal("F-0001", primera.Numero);
        Assert.Equal("F-0002", segunda.Numero);
        Assert.Equal(Ahora, segunda.FechaEmision);
    }

    [Fact]
    public async Task EmitirRectificativaAsync_UsaLaSerieRYElImporteEnNegativo()
    {
        await using var contexto = CrearContexto();
        var facturacion = new FacturacionLogica(contexto, new RelojFijo(Ahora));
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Entregado);

        var rectificativa = await facturacion.EmitirRectificativaAsync(pedido);

        Assert.Equal("R", rectificativa.Serie);
        Assert.Equal("R-0001", rectificativa.Numero);
        Assert.Equal(-121m, rectificativa.Importe);
    }

    [Fact]
    public async Task ObtenerPorPedidoAsync_DevuelveSoloLasDeEsePedido()
    {
        await using var contexto = CrearContexto();
        var facturacion = new FacturacionLogica(contexto, new RelojFijo(Ahora));
        var uno = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);
        var otro = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);
        await facturacion.EmitirAsync(uno);
        await contexto.SaveChangesAsync();
        await facturacion.EmitirAsync(otro);
        await contexto.SaveChangesAsync();

        var facturas = await facturacion.ObtenerPorPedidoAsync(uno.Id);

        Assert.Equal(uno.Id, Assert.Single(facturas).PedidoId);
    }
}
