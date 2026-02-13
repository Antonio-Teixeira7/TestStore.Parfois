using Moq;
using TestStore.Parfois.Application.Pedido;
using TestStore.Parfois.Domain.Pedido;
using Xunit;

namespace TestStore.Parfois.UnitTests.Application;

public class StatusServiceTests
{
	private readonly Mock<IPedidoRepository> _repositorio = new();
	private readonly Mock<IAvaliadorDeStatus> _avaliador = new();

	[Fact]
	public async Task Dado_pedido_inexistente_quando_avaliar_status_entao_retorna_codigo_pedido_invalido()
	{
		_repositorio.Setup(r => r.ObterPorIdAsync("123456-N", It.IsAny<CancellationToken>())).ReturnsAsync((Pedido?)null);
		_avaliador.Setup(a => a.Avaliar(null, "APROVADO", 3, 20)).Returns(new List<string> { StatusConstants.CodigoPedidoInvalido });
		var servico = new StatusService(_repositorio.Object, _avaliador.Object);
		var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 3, ValorAprovado = 20, Pedido = "123456-N" };

		var resultado = await servico.AvaliarStatusAsync(requisicao, default);

		Assert.Equal("123456-N", resultado.Pedido);
		Assert.Single(resultado.Status);
		Assert.Equal(StatusConstants.CodigoPedidoInvalido, resultado.Status[0]);
	}

	[Fact]
	public async Task Dado_pedido_existente_quando_avaliar_status_entao_retorna_status_do_avaliador()
	{
		var pedido = Pedido.Criar("123456", new[] { ItemPedido.Criar("A", 10, 1), ItemPedido.Criar("B", 5, 2) });
		_repositorio.Setup(r => r.ObterPorIdAsync("123456", It.IsAny<CancellationToken>())).ReturnsAsync(pedido);
		_avaliador.Setup(a => a.Avaliar(pedido, "APROVADO", 3, 20)).Returns(new List<string> { StatusConstants.Aprovado });
		var servico = new StatusService(_repositorio.Object, _avaliador.Object);
		var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 3, ValorAprovado = 20, Pedido = "123456" };

		var resultado = await servico.AvaliarStatusAsync(requisicao, default);

		Assert.Equal("123456", resultado.Pedido);
		Assert.Single(resultado.Status);
		Assert.Equal(StatusConstants.Aprovado, resultado.Status[0]);
	}
}
