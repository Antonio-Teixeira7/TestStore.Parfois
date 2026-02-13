using Microsoft.EntityFrameworkCore;
using TestStore.Parfois.Application.Pedido;
using TestStore.Parfois.Domain.Pedido;
using TestStore.Parfois.Infrastructure.Mappings;
using TestStore.Parfois.Infrastructure.Persistence;

namespace TestStore.Parfois.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
	private readonly AppDbContext _context;

	public PedidoRepository(AppDbContext context)
	{
		_context = context;
	}

	//Poderiamos usar "SELECT MAX(TRY_CAST(Id AS BIGINT)) FROM Pedidos" para não precisar carregar todos os IDs na memória, mas isso não é suportado por EF.InMemoryDatabase
	public async Task<string> ObterProximoCodigoAsync(CancellationToken cancellationToken)
	{
		var ids = await _context.Pedidos.Select(p => p.Id).ToListAsync(cancellationToken);
		long max = 0;
		foreach (var id in ids)
		{
			if (long.TryParse(id, out var num))
				max = Math.Max(max, num);
		}
		return (max + 1).ToString();
	}

	public async Task<Pedido?> ObterPorIdAsync(string id, CancellationToken cancellationToken)
	{
		var entity = await _context.Pedidos
			.Include(p => p.Itens)
			.AsNoTracking()
			.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

		return entity?.ToDomain();
	}

	public async Task<IEnumerable<Pedido>> ObterTodosAsync(CancellationToken cancellationToken)
	{
		var entities = await _context.Pedidos
			.Include(p => p.Itens)
			.AsNoTracking()
			.ToListAsync(cancellationToken);

		return entities.Select(e => e.ToDomain());
	}

	public async Task AdicionarAsync(Pedido pedido, CancellationToken cancellationToken)
	{
		var entity = pedido.ToEntity();
		await _context.Pedidos.AddAsync(entity, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);
	}

	//Poderiamos usar o ExecuteDeleteAsync para remover os itens antigos com melhor performance, mas isso não é suportado por EF.InMemoryDatabase
	public async Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken)
	{
		var existing = await _context.Pedidos
			.Include(p => p.Itens)
			.FirstOrDefaultAsync(p => p.Id == pedido.Id, cancellationToken);

		if (existing == null)
			return;

		_context.ItensPedido.RemoveRange(existing.Itens);

		foreach (var item in pedido.Itens)
		{
			_context.ItensPedido.Add(new ItemPedidoEntity
			{
				PedidoId = pedido.Id,
				Descricao = item.Descricao,
				PrecoUnitario = item.PrecoUnitario,
				Qtd = item.Qtd
			});
		}

		await _context.SaveChangesAsync(cancellationToken);
	}

	public async Task RemoverAsync(string id, CancellationToken cancellationToken)
	{
		var entity = await _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
		if (entity != null)
		{
			_context.Pedidos.Remove(entity);
			await _context.SaveChangesAsync(cancellationToken);
		}
	}
}
