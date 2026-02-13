namespace TestStore.Parfois.Domain.Pedido;

public interface IAvaliadorDeStatus
{
	IEnumerable<string> Avaliar(Pedido? pedido, string status, int itensAprovados, decimal valorAprovado);
}
