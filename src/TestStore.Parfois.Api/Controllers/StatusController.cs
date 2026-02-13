using Microsoft.AspNetCore.Mvc;
using TestStore.Parfois.Application.Pedido;

namespace TestStore.Parfois.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    private readonly IStatusService _statusService;

    public StatusController(IStatusService statusService)
    {
        _statusService = statusService;
    }

    [HttpPost]
    public async Task<ActionResult<StatusRespostaDto>> Avaliar(
        [FromBody] StatusRequisicaoDto requisicao,
        CancellationToken cancellationToken)
    {
        var resposta = await _statusService.AvaliarStatusAsync(requisicao, cancellationToken);
        return Ok(resposta);
    }
}
