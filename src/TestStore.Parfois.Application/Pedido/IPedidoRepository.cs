namespace TestStore.Parfois.Application.Pedido;

public interface IPedidoRepository
{
    Task<string> ObterProximoCodigoAsync(CancellationToken cancellationToken);
    Task<Domain.Pedido.Pedido?> ObterPorIdAsync(string id, CancellationToken cancellationToken);
    Task<IEnumerable<Domain.Pedido.Pedido>> ObterTodosAsync(CancellationToken cancellationToken);
    Task AdicionarAsync(Domain.Pedido.Pedido pedido, CancellationToken cancellationToken);
    Task AtualizarAsync(Domain.Pedido.Pedido pedido, CancellationToken cancellationToken);
    Task RemoverAsync(string id, CancellationToken cancellationToken);
}
