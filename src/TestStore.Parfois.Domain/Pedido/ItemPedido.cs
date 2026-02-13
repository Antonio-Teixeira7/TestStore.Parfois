namespace TestStore.Parfois.Domain.Pedido;

public class ItemPedido
{
    public string Descricao { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Qtd { get; private set; }

    public decimal ValorTotal => PrecoUnitario * Qtd;

    private ItemPedido() { }

    public static ItemPedido Criar(string descricao, decimal precoUnitario, int qtd)
    {
        return new ItemPedido
        {
            Descricao = descricao,
            PrecoUnitario = precoUnitario,
            Qtd = qtd
        };
    }
}
