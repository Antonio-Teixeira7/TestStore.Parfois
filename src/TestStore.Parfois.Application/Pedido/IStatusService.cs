namespace TestStore.Parfois.Application.Pedido;

public interface IStatusService
{
    Task<StatusRespostaDto> AvaliarStatusAsync(StatusRequisicaoDto requisicao, CancellationToken cancellationToken);
}
