namespace Pedidos.Tests.Apoyo;

// Un reloj que siempre da la misma hora, para probar los plazos sin depender del día
public class RelojFijo : TimeProvider
{
    private readonly DateTimeOffset _ahora;

    public RelojFijo(DateTime ahoraUtc)
    {
        _ahora = new DateTimeOffset(DateTime.SpecifyKind(ahoraUtc, DateTimeKind.Utc));
    }

    public override DateTimeOffset GetUtcNow() => _ahora;
}
