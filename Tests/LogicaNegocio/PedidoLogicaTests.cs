using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.LogicaNegocio;
using Pedidos.Models;
using Pedidos.Tests.Apoyo;
using static Pedidos.Tests.Apoyo.BaseDatosPruebas;

namespace Pedidos.Tests.LogicaNegocio;

public class PedidoLogicaTests
{
    private static PedidoLogica CrearLogica(AppDbContext contexto)
    {
        var reloj = new RelojFijo(Ahora);
        return new PedidoLogica(contexto, new FacturacionLogica(contexto, reloj), reloj);
    }

    [Fact]
    public async Task ConfirmarAsync_PedidoPendiente_LoConfirmaConSuTotalYSuFactura()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Pendiente);

        var resultado = await CrearLogica(contexto).ConfirmarAsync(pedido.Id);

        Assert.NotNull(resultado);
        Assert.Equal(EstadoPedido.Confirmado, resultado.Estado);
        Assert.Equal(121m, resultado.Total);
        Assert.Equal(Ahora, resultado.FechaConfirmacion);
        var factura = Assert.Single(await contexto.Facturas.ToListAsync());
        Assert.Equal("F-0001", factura.Numero);
        Assert.Equal(121m, factura.Importe);
    }

    [Fact]
    public async Task ConfirmarAsync_ConCodigoDeDescuento_AplicaSuPorcentaje()
    {
        await using var contexto = CrearContexto();
        contexto.Descuentos.Add(new Descuento { Codigo = "VERANO10", Porcentaje = 10 });
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Pendiente, codigoDescuento: "VERANO10");

        var resultado = await CrearLogica(contexto).ConfirmarAsync(pedido.Id);

        // 100 - 10 % = 90, más el 21 % = 108,90
        Assert.Equal(108.90m, resultado!.Total);
    }

    [Fact]
    public async Task ConfirmarAsync_PedidoYaConfirmado_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearLogica(contexto).ConfirmarAsync(pedido.Id));
    }

    [Fact]
    public async Task ConfirmarAsync_PedidoInexistente_DevuelveNull()
    {
        await using var contexto = CrearContexto();

        var resultado = await CrearLogica(contexto).ConfirmarAsync(99);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task EnviarAsync_PedidoConfirmado_LoMarcaComoEnviado()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);

        var resultado = await CrearLogica(contexto).EnviarAsync(pedido.Id);

        Assert.Equal(EstadoPedido.Enviado, resultado!.Estado);
        Assert.Equal(Ahora, resultado.FechaEnvio);
    }

    [Fact]
    public async Task EntregarAsync_PedidoSinEnviar_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearLogica(contexto).EntregarAsync(pedido.Id));
    }

    [Fact]
    public async Task DevolverAsync_EntregadoDentroDelPlazo_LoDevuelveYEmiteLaRectificativa()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Entregado, fechaEntrega: Ahora.AddDays(-5));

        var resultado = await CrearLogica(contexto).DevolverAsync(pedido.Id, "No es la talla");

        Assert.Equal(EstadoPedido.Devuelto, resultado!.Estado);
        Assert.Equal(Ahora, resultado.FechaDevolucion);
        Assert.Equal("No es la talla", resultado.MotivoDevolucion);
        var rectificativa = Assert.Single(await contexto.Facturas.ToListAsync());
        Assert.Equal("R-0001", rectificativa.Numero);
        Assert.Equal(-121m, rectificativa.Importe);
    }

    [Fact]
    public async Task DevolverAsync_ElUltimoDiaDelPlazo_LoDevuelve()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Entregado, fechaEntrega: Ahora.AddDays(-30));

        var resultado = await CrearLogica(contexto).DevolverAsync(pedido.Id, "Ya no lo necesito");

        Assert.Equal(EstadoPedido.Devuelto, resultado!.Estado);
    }

    [Fact]
    public async Task DevolverAsync_FueraDePlazo_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Entregado, fechaEntrega: Ahora.AddDays(-31));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(
            () => CrearLogica(contexto).DevolverAsync(pedido.Id, "Ya no lo necesito"));

        Assert.Contains("30 días", error.Message);
    }

    [Fact]
    public async Task DevolverAsync_PedidoSinEntregar_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Enviado);

        await Assert.ThrowsAsync<ReglaNegocioException>(
            () => CrearLogica(contexto).DevolverAsync(pedido.Id, "Ya no lo necesito"));
    }

    [Fact]
    public async Task DevolverAsync_PedidoInexistente_DevuelveNull()
    {
        await using var contexto = CrearContexto();

        var resultado = await CrearLogica(contexto).DevolverAsync(99, "Ya no lo necesito");

        Assert.Null(resultado);
    }

    [Fact]
    public async Task CrearAsync_CopiaElPrecioActualDelProducto()
    {
        await using var contexto = CrearContexto();
        var cliente = new Cliente { Nombre = "Ana", Email = "ana@example.com" };
        var producto = new Producto { Nombre = "Teclado", Precio = 59.90m };
        contexto.AddRange(cliente, producto);
        await contexto.SaveChangesAsync();

        var pedido = new Pedido
        {
            ClienteId = cliente.Id,
            Lineas = { new LineaPedido { ProductoId = producto.Id, Cantidad = 2 } }
        };
        var creado = await CrearLogica(contexto).CrearAsync(pedido);

        Assert.Equal(EstadoPedido.Pendiente, creado.Estado);
        Assert.Equal(Ahora, creado.FechaCreacion);
        Assert.Equal(59.90m, Assert.Single(creado.Lineas).PrecioUnitario);
    }

    [Fact]
    public async Task CrearAsync_ConClienteInexistente_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = new Pedido { ClienteId = 99 };

        await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearLogica(contexto).CrearAsync(pedido));
    }

    [Fact]
    public async Task CrearAsync_ConProductoRetirado_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var cliente = new Cliente { Nombre = "Ana", Email = "ana@example.com" };
        var retirado = new Producto { Nombre = "Webcam", Precio = 49m, Activo = false };
        contexto.AddRange(cliente, retirado);
        await contexto.SaveChangesAsync();

        var pedido = new Pedido
        {
            ClienteId = cliente.Id,
            Lineas = { new LineaPedido { ProductoId = retirado.Id, Cantidad = 1 } }
        };

        await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearLogica(contexto).CrearAsync(pedido));
    }

    [Fact]
    public async Task CancelarAsync_PedidoPendiente_LoCancelaSinFactura()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Pendiente);

        var resultado = await CrearLogica(contexto).CancelarAsync(pedido.Id, "El cliente ha pedido otro modelo");

        Assert.Equal(EstadoPedido.Cancelado, resultado!.Estado);
        Assert.Equal(Ahora, resultado.FechaCancelacion);
        Assert.Equal("El cliente ha pedido otro modelo", resultado.MotivoCancelacion);
        Assert.Empty(await contexto.Facturas.ToListAsync());
    }

    [Fact]
    public async Task CancelarAsync_PedidoConfirmado_LoCancelaYEmiteLaRectificativa()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Confirmado);

        var resultado = await CrearLogica(contexto).CancelarAsync(pedido.Id, "Pago rechazado");

        Assert.Equal(EstadoPedido.Cancelado, resultado!.Estado);
        var rectificativa = Assert.Single(await contexto.Facturas.ToListAsync());
        Assert.Equal("R-0001", rectificativa.Numero);
        Assert.Equal(-121m, rectificativa.Importe);
    }

    [Fact]
    public async Task CancelarAsync_PedidoEnviado_LanzaReglaNegocio()
    {
        await using var contexto = CrearContexto();
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Enviado);

        await Assert.ThrowsAsync<ReglaNegocioException>(
            () => CrearLogica(contexto).CancelarAsync(pedido.Id, "Ya no lo necesito"));
    }

    [Fact]
    public async Task CancelarAsync_PedidoInexistente_DevuelveNull()
    {
        await using var contexto = CrearContexto();

        var resultado = await CrearLogica(contexto).CancelarAsync(999, "Ya no lo necesito");

        Assert.Null(resultado);
    }

    [Fact]
    public async Task ConfirmarAsync_CodigoEnMinusculas_AplicaSuDescuento()
    {
        await using var contexto = CrearContexto();
        contexto.Descuentos.Add(new Descuento { Codigo = "VERANO10", Porcentaje = 10 });
        var pedido = await CrearPedidoAsync(contexto, EstadoPedido.Pendiente, codigoDescuento: "verano10");

        var resultado = await CrearLogica(contexto).ConfirmarAsync(pedido.Id);

        Assert.Equal(108.90m, resultado!.Total); // INC-1, RN-13: 100 - 10 %, con el 21 %
    }
}
