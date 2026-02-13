namespace TestStore.Parfois.Domain.Pedido;

public class AvaliadorDeStatus : IAvaliadorDeStatus
{
	public IEnumerable<string> Avaliar(Pedido? pedido, string status, int itensAprovados, decimal valorAprovado)
	{
		var resultado = new List<string>();

		if (pedido == null)
		{
			resultado.Add(StatusConstants.CodigoPedidoInvalido);
			return resultado;
		}

		if (string.Equals(status, StatusConstants.Reprovado, StringComparison.OrdinalIgnoreCase))
		{
			resultado.Add(StatusConstants.Reprovado);
			return resultado;
		}

		if (!string.Equals(status, StatusConstants.Aprovado, StringComparison.OrdinalIgnoreCase))
			return resultado;

		var valorTotal = pedido.ValorTotal;
		var qtdTotal = pedido.QuantidadeTotalItens;

		if (itensAprovados == qtdTotal && valorAprovado == valorTotal)
		{
			resultado.Add(StatusConstants.Aprovado);
			return resultado;
		}

		if (valorAprovado < valorTotal)
			resultado.Add(StatusConstants.AprovadoValorAMenor);

		if (itensAprovados < qtdTotal)
			resultado.Add(StatusConstants.AprovadoQtdAMenor);

		if (valorAprovado > valorTotal)
			resultado.Add(StatusConstants.AprovadoValorAMaior);

		if (itensAprovados > qtdTotal)
			resultado.Add(StatusConstants.AprovadoQtdAMaior);

		return resultado;
	}
}
