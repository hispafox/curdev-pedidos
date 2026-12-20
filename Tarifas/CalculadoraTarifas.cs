using Pedidos.Models;

namespace Pedidos.Tarifas;

// Las condiciones de venta de docs/app/pedidos.md, de RN-11 a RN-16, en el orden en que se aplican.
public static class CalculadoraTarifas
{
    private const decimal UmbralEnvioGratis = 50m;
    private const decimal UmbralDescuentoEmpresa = 1000m;

    public static decimal CalcularTotal(Pedido pedido, decimal porcentajeCodigo)
    {
        var subtotal = pedido.Lineas.Sum(ImporteLinea);
        subtotal = AplicarDescuentoEmpresa(subtotal, pedido.Cliente.Tipo);
        subtotal = AplicarCodigo(subtotal, porcentajeCodigo);

        var total = subtotal + GastosEnvio(subtotal, pedido.Cliente.Zona);
        total = total + total * Impuesto(pedido.Cliente.Zona);

        return Math.Round(total, 2); // RN-16
    }

    // RN-11: a partir de 10 unidades, un 5 % menos; a partir de 50, además un 10 % sobre lo que queda
    private static decimal ImporteLinea(LineaPedido linea)
    {
        var importe = linea.PrecioUnitario * linea.Cantidad;
        if (linea.Cantidad >= 10)
            importe = importe - importe * 0.05m;
        if (linea.Cantidad >= 50)
            importe = importe - importe * 0.10m;
        return importe;
    }

    // RN-12: una empresa que pasa de 1.000 € tiene un 3 % menos
    private static decimal AplicarDescuentoEmpresa(decimal subtotal, TipoCliente tipo)
        => tipo == TipoCliente.Empresa && subtotal > UmbralDescuentoEmpresa
            ? subtotal - subtotal * 0.03m
            : subtotal;

    // RN-13: el porcentaje del código, sobre el total
    private static decimal AplicarCodigo(decimal subtotal, decimal porcentaje)
        => porcentaje > 0 ? subtotal - subtotal * porcentaje / 100 : subtotal;

    // RN-14: los 50 € se cuentan después de los descuentos
    private static decimal GastosEnvio(decimal subtotal, Zona zona)
    {
        var porDebajoDelUmbral = subtotal <= UmbralEnvioGratis;
        return zona switch
        {
            Zona.Peninsula => porDebajoDelUmbral ? 4.95m : 0m,
            Zona.Baleares  => porDebajoDelUmbral ? 9.95m : 0m,
            _              => porDebajoDelUmbral ? 14.95m : 6.95m
        };
    }

    // RN-15: IGIC del 7 % en Canarias, IVA del 21 % en el resto, gastos de envío incluidos
    private static decimal Impuesto(Zona zona)
        => zona == Zona.Canarias ? 0.07m : 0.21m;
}
