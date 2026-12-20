namespace Pedidos.LogicaNegocio;

// Se lanza cuando una operación incumple una regla de negocio.
// La API la convierte en un 409 con el motivo en el detalle.
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}
