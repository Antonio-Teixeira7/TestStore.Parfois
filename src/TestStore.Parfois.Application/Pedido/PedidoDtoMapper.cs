namespace TestStore.Parfois.Application.Pedido;

public static class PedidoDtoMapper
{
    public static PedidoDto ToDto(this Domain.Pedido.Pedido pedido)
    {
        return new PedidoDto
        {
            Pedido = pedido.Id,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                Descricao = i.Descricao,
                PrecoUnitario = i.PrecoUnitario,
                Qtd = i.Qtd
            }).ToList()
        };
    }
}
