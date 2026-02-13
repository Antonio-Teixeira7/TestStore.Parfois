using Microsoft.AspNetCore.Mvc;
using TestStore.Parfois.Application.Pedido;

namespace TestStore.Parfois.Api.Controllers;

[ApiController]
[Route("api/pedido")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObterTodos(CancellationToken cancellationToken)
    {
        var pedidos = await _pedidoService.ObterTodosAsync(cancellationToken);
        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoDto>> ObterPorId(string id, CancellationToken cancellationToken)
    {
        var result = await _pedidoService.ObterPorIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(result.Error);
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Criar([FromBody] CriarPedidoDto dto, CancellationToken cancellationToken)
    {
        var result = await _pedidoService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Value.Pedido }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PedidoDto>> Atualizar(string id, [FromBody] AtualizarPedidoDto dto, CancellationToken cancellationToken)
    {
        var result = await _pedidoService.AtualizarAsync(id, dto, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(result.Error);
        return Ok(result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Remover(string id, CancellationToken cancellationToken)
    {
        var result = await _pedidoService.RemoverAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(result.Error);
        return NoContent();
    }
}
