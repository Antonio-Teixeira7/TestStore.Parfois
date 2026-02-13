using TestStore.Parfois.Application.Common;

namespace TestStore.Parfois.Application.Pedido;

public interface IPedidoService
{
    Task<Result<PedidoDto>> ObterPorIdAsync(string id, CancellationToken cancellationToken);
    Task<IEnumerable<PedidoDto>> ObterTodosAsync(CancellationToken cancellationToken);
    Task<Result<PedidoDto>> CriarAsync(CriarPedidoDto dto, CancellationToken cancellationToken);
    Task<Result<PedidoDto>> AtualizarAsync(string id, AtualizarPedidoDto dto, CancellationToken cancellationToken);
    Task<Result> RemoverAsync(string id, CancellationToken cancellationToken);
}
