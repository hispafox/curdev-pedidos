using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Dtos;
using Pedidos.Models;

namespace Pedidos.Tests.Integracion;

// Usa los datos de ejemplo: el 1 y el 8 están pendientes, y el 5 se entregó hace cinco días
[Collection(nameof(ApiSinParalelo))]
public class PedidosApiTests : IClassFixture<FabricaApi>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _cliente;

    public PedidosApiTests(FabricaApi fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    [Fact]
    public async Task ObtenerTodos_DevuelveLosPedidosConLasFechasEnUtc()
    {
        var respuesta = await _cliente.GetAsync("/api/pedidos");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        var pedidos = JsonSerializer.Deserialize<List<PedidoDto>>(cuerpo, Json)!;
        Assert.Equal(8, pedidos.Count);
        Assert.Matches("\"fechaCreacion\":\"[^\"]+Z\"", cuerpo);
    }

    [Fact]
    public async Task Confirmar_PedidoPendiente_EmiteSuFactura()
    {
        var respuesta = await _cliente.PostAsync("/api/pedidos/1/confirmar", null);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var pedido = await respuesta.Content.ReadFromJsonAsync<PedidoDto>(Json);
        Assert.Equal(EstadoPedido.Confirmado, pedido!.Estado);
        var facturas = await _cliente.GetFromJsonAsync<List<FacturaDto>>("/api/pedidos/1/facturas", Json);
        Assert.Equal("F", Assert.Single(facturas!).Serie);
    }

    [Fact]
    public async Task Devolver_PedidoEntregadoDentroDelPlazo_Devuelve200()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/5/devolver", new { motivo = "No funciona el ratón" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var pedido = await respuesta.Content.ReadFromJsonAsync<PedidoDto>(Json);
        Assert.Equal(EstadoPedido.Devuelto, pedido!.Estado);
    }

    [Fact]
    public async Task Devolver_SinMotivo_Devuelve400()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/5/devolver", new { motivo = "" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Devolver_PedidoInexistente_Devuelve404()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/999/devolver", new { motivo = "No llegó" });

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Devolver_PedidoPendiente_Devuelve409ConElMotivo()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/8/devolver", new { motivo = "Ya no lo quiero" });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>(Json);
        Assert.Equal("Solo se pueden devolver pedidos entregados.", problema!.Detail);
    }
}
