using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pedidos.LogicaNegocio;

namespace Pedidos.Controllers;

// Convierte las excepciones de negocio en un 409 con el motivo en el detalle.
// Cualquier otra excepción sigue su camino y acaba en un 500.
public class ManejadorReglasNegocio : IExceptionHandler
{
    private readonly IProblemDetailsService _problemas;

    public ManejadorReglasNegocio(IProblemDetailsService problemas)
    {
        _problemas = problemas;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken cancellationToken)
    {
        if (excepcion is not ReglaNegocioException)
            return false;

        contexto.Response.StatusCode = StatusCodes.Status409Conflict;
        return await _problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title  = "La operación no cumple las reglas del pedido",
                Detail = excepcion.Message
            }
        });
    }
}
