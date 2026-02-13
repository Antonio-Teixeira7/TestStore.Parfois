using TestStore.Parfois.Domain.Pedido;
using Xunit;

namespace TestStore.Parfois.UnitTests.Domain;

public class AvaliadorDeStatusTests
{
	private readonly IAvaliadorDeStatus _avaliador = new AvaliadorDeStatus();

	private static Pedido CriarPedidoExemplo()
	{
		var itens = new[]
		{
			ItemPedido.Criar("Item A", 10, 1),
			ItemPedido.Criar("Item B", 5, 2)
		};
		return TestStore.Parfois.Domain.Pedido.Pedido.Criar("123456", itens);
	}

	[Fact]
	public void Dado_status_quando_pedido_nao_existe_entao_retorna_codigo_pedido_invalido()
	{
		var resultado = _avaliador.Avaliar(null, "APROVADO", 3, 20);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.CodigoPedidoInvalido, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_pedido_existe_e_status_reprovado_entao_retorna_reprovado()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "REPROVADO", 0, 0);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.Reprovado, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_pedido_existe_itens_e_valor_iguais_e_aprovado_entao_retorna_aprovado()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 3, 20);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.Aprovado, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_valor_aprovado_menor_que_total_entao_retorna_aprovado_valor_a_menor()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 3, 10);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.AprovadoValorAMenor, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_qtd_aprovada_menor_que_total_entao_retorna_aprovado_qtd_a_menor()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 2, 20);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.AprovadoQtdAMenor, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_valor_aprovado_maior_que_total_entao_retorna_aprovado_valor_a_maior()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 3, 21);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.AprovadoValorAMaior, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_qtd_aprovada_maior_que_total_entao_retorna_aprovado_qtd_a_maior()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 4, 20);
		Assert.Single(resultado);
		Assert.Equal(StatusConstants.AprovadoQtdAMaior, resultado.First());
	}

	[Fact]
	public void Dado_status_quando_valor_maior_e_qtd_maior_entao_retorna_ambos_status()
	{
		var pedido = CriarPedidoExemplo();
		var resultado = _avaliador.Avaliar(pedido, "APROVADO", 4, 21);
		Assert.Equal(2, resultado.Count());
		Assert.Contains(StatusConstants.AprovadoValorAMaior, resultado);
		Assert.Contains(StatusConstants.AprovadoQtdAMaior, resultado);
	}
}
