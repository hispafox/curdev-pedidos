using System.Net;

namespace Pedidos.Tests.Integracion;

// Serilog apunta en un registro de todo el proceso: con dos API a la vez, lo de una acaba en el fichero de la otra
[CollectionDefinition(nameof(ApiSinParalelo), DisableParallelization = true)]
public class ApiSinParalelo;

// Lo que ayuda a trabajar con la API: el control de salud y el registro
[Collection(nameof(ApiSinParalelo))]
public class HerramientasApiTests
{
    [Fact]
    public async Task Health_ConLaBaseDeDatos_ContestaHealthy()
    {
        using var fabrica = new FabricaApi();

        var respuesta = await fabrica.CreateClient().GetStringAsync("/health");

        Assert.Equal("Healthy", respuesta);
    }

    [Fact]
    public async Task Registro_CadaPeticion_ApuntaSuRespuesta()
    {
        var fabrica = new FabricaApi();

        var respuesta = await fabrica.CreateClient().GetAsync("/api/pedidos");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        fabrica.Dispose();

        Assert.Contains("HTTP GET /api/pedidos responded 200", fabrica.Registro.Replace("\"", ""));
    }
}
