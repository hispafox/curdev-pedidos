using Pedidos.Models;

namespace Pedidos.Tarifas;

// Cálculo del total de un pedido. Viene del sistema anterior y no tiene pruebas.
public static class CalculadoraTarifas
{
    public static decimal CalcularTotal(Pedido p, decimal pctDto)
    {
        decimal t = 0;
        foreach (var l in p.Lineas)
        {
            var imp = l.PrecioUnitario * l.Cantidad;
            if (l.Cantidad >= 10)
            {
                imp = imp - imp * 0.05m;
                if (l.Cantidad >= 50)
                    imp = imp - imp * 0.10m;
            }
            t = t + imp;
        }

        if (p.Cliente.Tipo == TipoCliente.Empresa)
        {
            if (t > 1000)
                t = t - t * 0.03m;
        }

        if (pctDto > 0)
            t = t - t * pctDto / 100;

        decimal env = 0;
        if (t <= 50)
        {
            if (p.Cliente.Zona == Zona.Peninsula)
                env = 4.95m;
            else if (p.Cliente.Zona == Zona.Baleares)
                env = 9.95m;
            else
                env = 14.95m;
        }
        else
        {
            if (p.Cliente.Zona == Zona.Canarias)
                env = 6.95m;
        }
        t = t + env;

        if (p.Cliente.Zona == Zona.Canarias)
            t = t + t * 0.07m;
        else
            t = t + t * 0.21m;

        return Math.Round(t, 2);
    }
}
