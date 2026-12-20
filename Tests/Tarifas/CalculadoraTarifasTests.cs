using Pedidos.Models;
using Pedidos.Tarifas;

namespace Pedidos.Tests.Tarifas;

// Pruebas de caracterización: fijan lo que el cálculo heredado hace hoy, antes de tocarlo.
// Cada caso lleva la regla de docs/app/pedidos.md que comprueba.
public class CalculadoraTarifasTests
{
    private static Pedido NuevoPedido(TipoCliente tipo, Zona zona, params (decimal Precio, int Cantidad)[] lineas)
    {
        var pedido = new Pedido { Cliente = new Cliente { Nombre = "Cliente de prueba", Tipo = tipo, Zona = zona } };
        foreach (var (precio, cantidad) in lineas)
            pedido.Lineas.Add(new LineaPedido { PrecioUnitario = precio, Cantidad = cantidad });
        return pedido;
    }

    [Fact]
    public void CalcularTotal_ParticularDeLaPeninsula_SumaElIva()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (100m, 1));

        Assert.Equal(121.00m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-15
    }

    [Fact]
    public void CalcularTotal_DiezUnidades_DescuentaUnCincoPorCiento()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (10m, 10));

        Assert.Equal(114.95m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-11: 100 - 5 % = 95
    }

    [Fact]
    public void CalcularTotal_CincuentaUnidades_DescuentaAdemasUnDiezPorCiento()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (20m, 50));

        Assert.Equal(1034.55m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-11: 1000 - 5 % - 10 % = 855
    }

    [Fact]
    public void CalcularTotal_EmpresaDeMasDeMilEuros_DescuentaUnTresPorCiento()
    {
        var pedido = NuevoPedido(TipoCliente.Empresa, Zona.Peninsula, (1100m, 1));

        Assert.Equal(1291.07m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-12: 1100 - 3 % = 1067
    }

    [Fact]
    public void CalcularTotal_EmpresaDeMilEurosJustos_NoDescuenta()
    {
        var pedido = NuevoPedido(TipoCliente.Empresa, Zona.Peninsula, (1000m, 1));

        Assert.Equal(1210.00m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-12: «pasa de 1.000 €»
    }

    [Fact]
    public void CalcularTotal_ConCodigoDelDiezPorCiento_LoDescuentaDelTotal()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (100m, 1));

        Assert.Equal(108.90m, CalculadoraTarifas.CalcularTotal(pedido, 10)); // RN-13
    }

    [Theory]
    [InlineData(Zona.Peninsula, 54.39)] // 40 + 4,95, con el 21 %
    [InlineData(Zona.Baleares, 60.44)]  // 40 + 9,95, con el 21 %
    [InlineData(Zona.Canarias, 58.80)]  // 40 + 14,95, con el 7 %
    public void CalcularTotal_PorDebajoDeCincuentaEuros_CobraElEnvioDeSuZona(Zona zona, decimal esperado)
    {
        var pedido = NuevoPedido(TipoCliente.Particular, zona, (40m, 1));

        Assert.Equal(esperado, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-14 y RN-15
    }

    [Fact]
    public void CalcularTotal_CanariasPorEncimaDeCincuentaEuros_CobraEnvioReducido()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Canarias, (100m, 1));

        Assert.Equal(114.44m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-14: 100 + 6,95, con el 7 %
    }

    [Fact]
    public void CalcularTotal_UnCodigoQueDejaElPedidoPorDebajoDeCincuenta_CobraEnvio()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (55m, 1));

        Assert.Equal(65.88m, CalculadoraTarifas.CalcularTotal(pedido, 10)); // RN-14: los 50 € se cuentan después de los descuentos
    }

    // INC-2: el envío es gratis «a partir de» 50 €, así que con 50 € justos ya no se cobra
    [Fact]
    public void CalcularTotal_CincuentaEurosJustos_NoCobraEnvio()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Peninsula, (25m, 2));

        Assert.Equal(60.50m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-14
    }

    [Fact]
    public void CalcularTotal_CanariasConCincuentaEurosJustos_CobraEnvioReducido()
    {
        var pedido = NuevoPedido(TipoCliente.Particular, Zona.Canarias, (25m, 2));

        Assert.Equal(60.94m, CalculadoraTarifas.CalcularTotal(pedido, 0)); // RN-14: 50 + 6,95, con el 7 %
    }
}
