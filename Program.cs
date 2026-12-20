using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Pedidos.Controllers;
using Pedidos.Data;
using Pedidos.LogicaNegocio;
using Pedidos.Services;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<IFacturacionLogica, FacturacionLogica>();
builder.Services.AddScoped<IPedidoLogica, PedidoLogica>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorReglasNegocio>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
// Qué se apunta y dónde está en «Serilog», en appsettings.json.
builder.Services.AddSerilog((servicios, registro) => registro
    .ReadFrom.Configuration(servicios.GetRequiredService<IConfiguration>())
    .ReadFrom.Services(servicios));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    contexto.Database.Migrate();
    DatosEjemplo.Inicializar(contexto);
}

// Va primero para apuntar la respuesta que sale de verdad, también la de un error.
app.UseSerilogRequestLogging();
app.UseExceptionHandler();

app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();

// Hace Program accesible para las pruebas de integración
public partial class Program { }
