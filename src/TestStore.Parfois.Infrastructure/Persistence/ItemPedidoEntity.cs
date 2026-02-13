namespace TestStore.Parfois.Infrastructure.Persistence;

public class ItemPedidoEntity
{
    public int Id { get; set; }
    public string PedidoId { get; set; }
    public string Descricao { get; set; }
    public decimal PrecoUnitario { get; set; }
    public int Qtd { get; set; }
    public PedidoEntity Pedido { get; set; }
}
