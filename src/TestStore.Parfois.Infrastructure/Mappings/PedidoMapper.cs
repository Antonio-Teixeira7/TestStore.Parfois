using TestStore.Parfois.Domain.Pedido;
using TestStore.Parfois.Infrastructure.Persistence;

namespace TestStore.Parfois.Infrastructure.Mappings;

public static class PedidoMapper
{
    public static Pedido ToDomain(this PedidoEntity entity)
    {
        var itens = entity.Itens
            .OrderBy(i => i.Id)
            .Select(i => ItemPedido.Criar(i.Descricao, i.PrecoUnitario, i.Qtd));

        return Pedido.Criar(entity.Id, itens);
    }

    public static PedidoEntity ToEntity(this Pedido pedido)
    {
        return new PedidoEntity
        {
            Id = pedido.Id,
            Itens = pedido.Itens.Select(i => new ItemPedidoEntity
            {
                PedidoId = pedido.Id,
                Descricao = i.Descricao,
                PrecoUnitario = i.PrecoUnitario,
                Qtd = i.Qtd
            }).ToList()
        };
    }
}
