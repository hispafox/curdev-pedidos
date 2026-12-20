using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Dtos;
using Pedidos.Models;

namespace Pedidos.Tests.Integracion;

// Usa los datos de ejemplo: el 1 está pendiente, el 2 confirmado y el 3 enviado
[Collection(nameof(ApiSinParalelo))]
public class CancelarPedidoApiTests : IClassFixture<FabricaApi>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _cliente;

    public CancelarPedidoApiTests(FabricaApi fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    [Fact]
    public async Task Cancelar_PedidoPendiente_Devuelve200()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/1/cancelar", new { motivo = "El cliente ha pedido otro modelo" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var pedido = await respuesta.Content.ReadFromJsonAsync<PedidoDto>(Json);
        Assert.Equal(EstadoPedido.Cancelado, pedido!.Estado);
        Assert.Equal("El cliente ha pedido otro modelo", pedido.MotivoCancelacion);
    }

    [Fact]
    public async Task Cancelar_PedidoConfirmado_EmiteLaRectificativa()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/2/cancelar", new { motivo = "Pago rechazado" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var facturas = await _cliente.GetFromJsonAsync<List<FacturaDto>>("/api/pedidos/2/facturas", Json);
        Assert.Equal(["F", "R"], facturas!.Select(f => f.Serie));
        Assert.Equal(-facturas[0].Importe, facturas[1].Importe);
    }

    [Fact]
    public async Task Cancelar_SinMotivo_Devuelve400()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/1/cancelar", new { motivo = "" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Cancelar_PedidoInexistente_Devuelve404()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/999/cancelar", new { motivo = "Ya no lo necesito" });

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Cancelar_PedidoEnviado_Devuelve409ConElMotivo()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos/3/cancelar", new { motivo = "Ya no lo necesito" });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>(Json);
        Assert.Equal("Solo se pueden cancelar pedidos pendientes o confirmados.", problema!.Detail);
    }
}
