namespace TestStore.Parfois.Domain.Pedido;

public class Pedido
{
    public string Id { get; private set; }
    public IEnumerable<ItemPedido> Itens => _itens.AsReadOnly();
    private readonly List<ItemPedido> _itens;

    public decimal ValorTotal => _itens.Sum(i => i.ValorTotal);
    public int QuantidadeTotalItens => _itens.Sum(i => i.Qtd);

    private Pedido()
    {
        _itens = new List<ItemPedido>();
    }

    public static Pedido Criar(string id, IEnumerable<ItemPedido> itens)
    {
        var pedido = new Pedido
        {
            Id = id
        };
        pedido._itens.AddRange(itens);
        return pedido;
    }

    public void AtualizarItens(IEnumerable<ItemPedido> itens)
    {
        _itens.Clear();
        _itens.AddRange(itens);
    }
}
