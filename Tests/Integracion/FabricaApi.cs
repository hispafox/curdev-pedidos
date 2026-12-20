using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pedidos.Data;

namespace Pedidos.Tests.Integracion;

// Levanta la API en memoria con su propia base de datos SQLite, con los datos de ejemplo
public class FabricaApi : WebApplicationFactory<Program>
{
    private readonly string _rutaBaseDatos =
        Path.Combine(Path.GetTempPath(), $"pedidos-pruebas-{Guid.NewGuid():N}.db");

    private readonly string _rutaRegistro =
        Path.Combine(AppContext.BaseDirectory, "logs", $"{Guid.NewGuid():N}-.log");

    // Lo que ha apuntado la API en su fichero. Está completo después de cerrarla
    public string Registro =>
        string.Concat(Directory.GetFiles(Path.GetDirectoryName(_rutaRegistro)!, $"{Path.GetFileNameWithoutExtension(_rutaRegistro)}*")
            .Select(File.ReadAllText));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Cada API apunta en su propio fichero. Con UseSetting no vale: Serilog no encuentra el destino
        builder.ConfigureAppConfiguration(configuracion =>
            configuracion.AddInMemoryCollection([new("Serilog:WriteTo:1:Args:path", _rutaRegistro)]));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={_rutaBaseDatos}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(_rutaBaseDatos))
            File.Delete(_rutaBaseDatos);
    }
}
