namespace TestStore.Parfois.Infrastructure.Persistence;

public class PedidoEntity
{
    public string Id { get; set; }
    public ICollection<ItemPedidoEntity> Itens { get; set; }
}
