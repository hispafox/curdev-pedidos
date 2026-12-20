using Pedidos.Models;
using Pedidos.Tarifas;

namespace Pedidos.Data;

// Datos de ejemplo para la demo. Cada pedido está en un estado distinto,
// y el 4 y el 8 son los de las incidencias de docs/incidencias.md.
public static class DatosEjemplo
{
    public static void Inicializar(AppDbContext contexto)
    {
        if (contexto.Clientes.Any())
            return;

        var ahora = DateTime.UtcNow;

        var ana       = new Cliente { Id = 1, Nombre = "Ana Ruiz",             Email = "ana.ruiz@example.com",     Tipo = TipoCliente.Particular, Zona = Zona.Peninsula };
        var norte     = new Cliente { Id = 2, Nombre = "Distribuciones Norte", Email = "compras@example.com",      Tipo = TipoCliente.Empresa,    Zona = Zona.Peninsula };
        var marcos    = new Cliente { Id = 3, Nombre = "Marcos Vidal",         Email = "marcos.vidal@example.com", Tipo = TipoCliente.Particular, Zona = Zona.Baleares };
        var lucia     = new Cliente { Id = 4, Nombre = "Lucía Medina",         Email = "lucia.medina@example.com", Tipo = TipoCliente.Particular, Zona = Zona.Canarias };
        contexto.Clientes.AddRange(ana, norte, marcos, lucia);

        var teclado    = new Producto { Id = 1, Nombre = "Teclado mecánico",   Precio = 59.90m };
        var raton      = new Producto { Id = 2, Nombre = "Ratón inalámbrico",  Precio = 24.95m };
        var monitor    = new Producto { Id = 3, Nombre = "Monitor de 27\"",    Precio = 229.00m };
        var cable      = new Producto { Id = 4, Nombre = "Cable USB-C",        Precio = 9.90m };
        var alfombrilla = new Producto { Id = 5, Nombre = "Alfombrilla XL",    Precio = 25.00m };
        var webcam     = new Producto { Id = 6, Nombre = "Webcam HD",          Precio = 49.00m, Activo = false };
        contexto.Productos.AddRange(teclado, raton, monitor, cable, alfombrilla, webcam);

        contexto.Descuentos.AddRange(
            new Descuento { Id = 1, Codigo = "VERANO10",    Porcentaje = 10 },
            new Descuento { Id = 2, Codigo = "BIENVENIDA5", Porcentaje = 5 },
            new Descuento { Id = 3, Codigo = "EMPRESA15",   Porcentaje = 15 });

        var p1 = NuevoPedido(1, ana, ahora.AddDays(-1), NuevaLinea(teclado, 1), NuevaLinea(raton, 1));

        var p2 = NuevoPedido(2, norte, ahora.AddDays(-3), NuevaLinea(monitor, 5), NuevaLinea(cable, 20));
        Confirmar(p2, ahora.AddDays(-2));

        var p3 = NuevoPedido(3, marcos, ahora.AddDays(-6), NuevaLinea(teclado, 1));
        Confirmar(p3, ahora.AddDays(-5));
        p3.Estado = EstadoPedido.Enviado;
        p3.FechaEnvio = ahora.AddDays(-4);

        // Incidencia INC-1: el código de descuento se guardó tal como lo escribió el cliente
        var p4 = NuevoPedido(4, ana, ahora.AddHours(-2), NuevaLinea(monitor, 1));
        p4.CodigoDescuento = "verano10";

        var p5 = NuevoPedido(5, lucia, ahora.AddDays(-12), NuevaLinea(raton, 2), NuevaLinea(alfombrilla, 1));
        Confirmar(p5, ahora.AddDays(-11));
        Entregar(p5, ahora.AddDays(-9), ahora.AddDays(-5));

        var p6 = NuevoPedido(6, norte, ahora.AddDays(-60), NuevaLinea(teclado, 10));
        Confirmar(p6, ahora.AddDays(-59));
        Entregar(p6, ahora.AddDays(-57), ahora.AddDays(-45));

        var p7 = NuevoPedido(7, marcos, ahora.AddDays(-30), NuevaLinea(monitor, 1));
        Confirmar(p7, ahora.AddDays(-29));
        Entregar(p7, ahora.AddDays(-27), ahora.AddDays(-25));
        p7.Estado = EstadoPedido.Devuelto;
        p7.FechaDevolucion = ahora.AddDays(-20);
        p7.MotivoDevolucion = "Llegó con la caja dañada.";

        // Incidencia INC-2: 50 euros justos antes de gastos de envío
        var p8 = NuevoPedido(8, ana, ahora.AddHours(-1), NuevaLinea(alfombrilla, 2));

        contexto.Pedidos.AddRange(p1, p2, p3, p4, p5, p6, p7, p8);

        // Las facturas, por orden de confirmación
        contexto.Facturas.AddRange(
            NuevaFactura(p6, "F-0001"),
            NuevaFactura(p7, "F-0002"),
            NuevaFactura(p5, "F-0003"),
            NuevaFactura(p3, "F-0004"),
            NuevaFactura(p2, "F-0005"),
            new Factura { PedidoId = p7.Id, Serie = "R", Numero = "R-0001", FechaEmision = p7.FechaDevolucion.Value, Importe = -p7.Total!.Value });

        contexto.SaveChanges();
    }

    private static Pedido NuevoPedido(int id, Cliente cliente, DateTime fecha, params LineaPedido[] lineas) => new()
    {
        Id            = id,
        Cliente       = cliente,
        FechaCreacion = fecha,
        Estado        = EstadoPedido.Pendiente,
        Lineas        = lineas.ToList()
    };

    private static LineaPedido NuevaLinea(Producto producto, int cantidad)
        => new() { Producto = producto, Cantidad = cantidad, PrecioUnitario = producto.Precio };

    private static void Confirmar(Pedido pedido, DateTime fecha)
    {
        pedido.Total = CalculadoraTarifas.CalcularTotal(pedido, 0);
        pedido.Estado = EstadoPedido.Confirmado;
        pedido.FechaConfirmacion = fecha;
    }

    private static void Entregar(Pedido pedido, DateTime fechaEnvio, DateTime fechaEntrega)
    {
        pedido.Estado = EstadoPedido.Entregado;
        pedido.FechaEnvio = fechaEnvio;
        pedido.FechaEntrega = fechaEntrega;
    }

    private static Factura NuevaFactura(Pedido pedido, string numero) => new()
    {
        PedidoId     = pedido.Id,
        Serie        = "F",
        Numero       = numero,
        FechaEmision = pedido.FechaConfirmacion!.Value,
        Importe      = pedido.Total!.Value
    };
}
