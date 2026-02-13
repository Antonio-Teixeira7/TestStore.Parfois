using TestStore.Parfois.Application.Common;
using TestStore.Parfois.Domain.Pedido;

namespace TestStore.Parfois.Application.Pedido;

public class PedidoService : IPedidoService
{
	private readonly IPedidoRepository _repositorio;

	public PedidoService(IPedidoRepository repositorio)
	{
		_repositorio = repositorio;
	}

	public async Task<Result<PedidoDto>> ObterPorIdAsync(string id, CancellationToken cancellationToken)
	{
		var pedido = await _repositorio.ObterPorIdAsync(id, cancellationToken);

		if (pedido == null)
			return Result<PedidoDto>.Fail("Pedido não encontrado.");

		return Result<PedidoDto>.Ok(pedido.ToDto());
	}

	public async Task<IEnumerable<PedidoDto>> ObterTodosAsync(CancellationToken cancellationToken)
	{
		var pedidos = await _repositorio.ObterTodosAsync(cancellationToken);
		return pedidos.Select(p => p.ToDto());
	}

	public async Task<Result<PedidoDto>> CriarAsync(CriarPedidoDto dto, CancellationToken cancellationToken)
	{
		var codigo = await _repositorio.ObterProximoCodigoAsync(cancellationToken);
		var itens = dto.Itens.Select(i => ItemPedido.Criar(i.Descricao, i.PrecoUnitario, i.Qtd));
		var pedido = Domain.Pedido.Pedido.Criar(codigo, itens);

		await _repositorio.AdicionarAsync(pedido, cancellationToken);
		return Result<PedidoDto>.Ok(pedido.ToDto());
	}

	public async Task<Result<PedidoDto>> AtualizarAsync(string id, AtualizarPedidoDto dto, CancellationToken cancellationToken)
	{
		var pedido = await _repositorio.ObterPorIdAsync(id, cancellationToken);
		if (pedido == null)
			return Result<PedidoDto>.Fail("Pedido não encontrado.");

		var itens = dto.Itens.Select(i => ItemPedido.Criar(i.Descricao, i.PrecoUnitario, i.Qtd)).ToList();

		pedido.AtualizarItens(itens);
		await _repositorio.AtualizarAsync(pedido, cancellationToken);
		return Result<PedidoDto>.Ok(pedido.ToDto());
	}

	public async Task<Result> RemoverAsync(string id, CancellationToken cancellationToken)
	{
		await _repositorio.RemoverAsync(id, cancellationToken);
		return Result.Ok();
	}
}
