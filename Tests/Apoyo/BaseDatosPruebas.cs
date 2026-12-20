using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Tests.Apoyo;

public static class BaseDatosPruebas
{
    public static readonly DateTime Ahora = new(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);

    public static AppDbContext CrearContexto()
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"pedidos_{Guid.NewGuid():N}")
            .Options;

        return new AppDbContext(opciones);
    }

    // Un pedido de 100 euros de un particular de la península: sin envío, con el 21 % son 121 euros
    public static async Task<Pedido> CrearPedidoAsync(
        AppDbContext contexto,
        EstadoPedido estado,
        string? codigoDescuento = null,
        DateTime? fechaEntrega = null)
    {
        var pedido = new Pedido
        {
            Cliente         = new Cliente { Nombre = "Cliente de prueba", Email = "cliente@example.com", Tipo = TipoCliente.Particular, Zona = Zona.Peninsula },
            Estado          = estado,
            CodigoDescuento = codigoDescuento,
            FechaCreacion   = Ahora.AddDays(-40),
            FechaEntrega    = fechaEntrega,
            Total           = estado == EstadoPedido.Pendiente ? null : 121m,
            Lineas          =
            {
                new LineaPedido
                {
                    Producto       = new Producto { Nombre = "Producto de prueba", Precio = 100m },
                    Cantidad       = 1,
                    PrecioUnitario = 100m
                }
            }
        };

        contexto.Pedidos.Add(pedido);
        await contexto.SaveChangesAsync();
        return pedido;
    }
}
