using Moq;
using TestStore.Parfois.Application.Pedido;
using TestStore.Parfois.Domain.Pedido;
using Xunit;

namespace TestStore.Parfois.UnitTests.Application;

public class PedidoServiceTests
{
	private readonly Mock<IPedidoRepository> _repositorio = new();

	[Fact]
	public async Task Dado_id_existente_quando_obter_por_id_entao_retorna_result_com_pedido_dto()
	{
		var pedido = Pedido.Criar("123", [ItemPedido.Criar("Item", 10, 1)]);
		_repositorio.Setup(r => r.ObterPorIdAsync("123", It.IsAny<CancellationToken>())).ReturnsAsync(pedido);
		var servico = new PedidoService(_repositorio.Object);

		var resultado = await servico.ObterPorIdAsync("123", default);

		Assert.True(resultado.IsSuccess);
		Assert.Equal("123", resultado.Value.Pedido);
		Assert.Single(resultado.Value.Itens);
		Assert.Equal("Item", resultado.Value.Itens[0].Descricao);
		Assert.Equal(10, resultado.Value.Itens[0].PrecoUnitario);
		Assert.Equal(1, resultado.Value.Itens[0].Qtd);
	}

	[Fact]
	public async Task Dado_id_inexistente_quando_obter_por_id_entao_retorna_result_falha()
	{
		_repositorio.Setup(r => r.ObterPorIdAsync("999", It.IsAny<CancellationToken>())).ReturnsAsync((Pedido?)null);
		var servico = new PedidoService(_repositorio.Object);

		var resultado = await servico.ObterPorIdAsync("999", default);

		Assert.False(resultado.IsSuccess);
		Assert.False(string.IsNullOrEmpty(resultado.Error));
	}

	[Fact]
	public async Task Dado_dto_valido_quando_criar_entao_gera_codigo_adiciona_e_retorna_result_com_pedido()
	{
		_repositorio.Setup(r => r.ObterProximoCodigoAsync(It.IsAny<CancellationToken>())).ReturnsAsync("456");
		_repositorio.Setup(r => r.AdicionarAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
		var servico = new PedidoService(_repositorio.Object);
		var dto = new CriarPedidoDto
		{
			Itens = new List<ItemPedidoDto> { new() { Descricao = "X", PrecoUnitario = 5, Qtd = 2 } }
		};

		var resultado = await servico.CriarAsync(dto, default);

		Assert.True(resultado.IsSuccess);
		Assert.Equal("456", resultado.Value.Pedido);
		Assert.Single(resultado.Value.Itens);
		_repositorio.Verify(r => r.ObterProximoCodigoAsync(It.IsAny<CancellationToken>()), Times.Once);
		_repositorio.Verify(r => r.AdicionarAsync(It.Is<Pedido>(p => p.Id == "456" && p.QuantidadeTotalItens == 2), It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task Dado_id_inexistente_quando_remover_entao_retorna_result_ok()
	{
		_repositorio.Setup(r => r.ObterPorIdAsync("999", It.IsAny<CancellationToken>())).ReturnsAsync((Pedido?)null);
		var servico = new PedidoService(_repositorio.Object);

		var resultado = await servico.RemoverAsync("999", default);

		Assert.True(resultado.IsSuccess);
		_repositorio.Verify(r => r.RemoverAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
	}
}
