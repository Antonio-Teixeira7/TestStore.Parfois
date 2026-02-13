using TestStore.Parfois.Domain.Pedido;

namespace TestStore.Parfois.Application.Pedido;

public class StatusService : IStatusService
{
    private readonly IPedidoRepository _repositorio;
    private readonly IAvaliadorDeStatus _avaliador;

    public StatusService(IPedidoRepository repositorio, IAvaliadorDeStatus avaliador)
    {
        _repositorio = repositorio;
        _avaliador = avaliador;
    }

    public async Task<StatusRespostaDto> AvaliarStatusAsync(StatusRequisicaoDto requisicao, CancellationToken cancellationToken)
    {
        var pedido = await _repositorio.ObterPorIdAsync(requisicao.Pedido, cancellationToken);
        var statusLista = _avaliador.Avaliar(
            pedido,
            requisicao.Status,
            requisicao.ItensAprovados,
            requisicao.ValorAprovado);

        return new StatusRespostaDto
        {
            Pedido = requisicao.Pedido,
            Status = statusLista.ToList()
        };
    }
}
