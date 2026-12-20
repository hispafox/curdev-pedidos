using Microsoft.AspNetCore.Mvc;
using Pedidos.Dtos;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _servicio;

    public PedidosController(IPedidoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObtenerTodos([FromQuery] EstadoPedido? estado)
    {
        var pedidos = await _servicio.ObtenerTodosAsync(estado);
        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id)
    {
        var pedido = await _servicio.ObtenerPorIdAsync(id);
        if (pedido is null)
            return NotFound();
        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Crear(CrearPedidoDto dto)
    {
        var creado = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPost("{id}/confirmar")]
    public async Task<ActionResult<PedidoDto>> Confirmar(int id)
    {
        var resultado = await _servicio.ConfirmarAsync(id);
        if (resultado is null)
            return NotFound();
        return Ok(resultado);
    }

    [HttpPost("{id}/enviar")]
    public async Task<ActionResult<PedidoDto>> Enviar(int id)
    {
        var resultado = await _servicio.EnviarAsync(id);
        if (resultado is null)
            return NotFound();
        return Ok(resultado);
    }

    [HttpPost("{id}/entregar")]
    public async Task<ActionResult<PedidoDto>> Entregar(int id)
    {
        var resultado = await _servicio.EntregarAsync(id);
        if (resultado is null)
            return NotFound();
        return Ok(resultado);
    }

    [HttpPost("{id}/devolver")]
    public async Task<ActionResult<PedidoDto>> Devolver(int id, DevolverPedidoDto dto)
    {
        var resultado = await _servicio.DevolverAsync(id, dto);
        if (resultado is null)
            return NotFound();
        return Ok(resultado);
    }

    [HttpPost("{id}/cancelar")]
    public async Task<ActionResult<PedidoDto>> Cancelar(int id, CancelarPedidoDto dto)
    {
        var resultado = await _servicio.CancelarAsync(id, dto);
        if (resultado is null)
            return NotFound();
        return Ok(resultado);
    }

    [HttpGet("{id}/facturas")]
    public async Task<ActionResult<IEnumerable<FacturaDto>>> ObtenerFacturas(int id)
    {
        var facturas = await _servicio.ObtenerFacturasAsync(id);
        if (facturas is null)
            return NotFound();
        return Ok(facturas);
    }
}
