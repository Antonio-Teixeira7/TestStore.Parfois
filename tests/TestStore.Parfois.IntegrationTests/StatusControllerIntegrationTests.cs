using System.Net;
using System.Net.Http.Json;
using TestStore.Parfois.Application.Pedido;
using TestStore.Parfois.Domain.Pedido;
using Xunit;

namespace TestStore.Parfois.IntegrationTests;

[Collection("Integration")]
public class StatusControllerIntegrationTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly HttpClient _client;

    public StatusControllerIntegrationTests(WebApplicationFactoryFixture factory)
    {
        _client = factory.CreateClient();
    }

    private static CriarPedidoDto CriarPedidoExemplo()
    {
        return new CriarPedidoDto
        {
            Itens = new List<ItemPedidoDto>
            {
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 },
                new() { Descricao = "Item B", PrecoUnitario = 5, Qtd = 2 }
            }
        };
    }

    private async Task<string> CriarPedidoERetornarCodigo()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/pedido", CriarPedidoExemplo());
        createResponse.EnsureSuccessStatusCode();
        var criado = await createResponse.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(criado);
        return criado.Pedido;
    }

    [Fact]
    public async Task Dado_status_aprovado_com_itens_e_valor_iguais_quando_post_status_entao_retorna_aprovado()
    {
        var codigoPedido = await CriarPedidoERetornarCodigo();
        var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 3, ValorAprovado = 20, Pedido = codigoPedido };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Equal(codigoPedido, resposta.Pedido);
        Assert.Single(resposta.Status);
        Assert.Equal(StatusConstants.Aprovado, resposta.Status[0]);
    }

    [Fact]
    public async Task Dado_status_aprovado_com_valor_menor_quando_post_status_entao_retorna_aprovado_valor_a_menor()
    {
        var codigoPedido = await CriarPedidoERetornarCodigo();
        var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 3, ValorAprovado = 10, Pedido = codigoPedido };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Single(resposta.Status);
        Assert.Equal(StatusConstants.AprovadoValorAMenor, resposta.Status[0]);
    }

    [Fact]
    public async Task Dado_status_aprovado_com_valor_maior_e_qtd_maior_quando_post_status_entao_retorna_ambos()
    {
        var codigoPedido = await CriarPedidoERetornarCodigo();
        var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 4, ValorAprovado = 21, Pedido = codigoPedido };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Equal(2, resposta.Status.Count);
        Assert.Contains(StatusConstants.AprovadoValorAMaior, resposta.Status);
        Assert.Contains(StatusConstants.AprovadoQtdAMaior, resposta.Status);
    }

    [Fact]
    public async Task Dado_status_aprovado_com_qtd_menor_quando_post_status_entao_retorna_aprovado_qtd_a_menor()
    {
        var codigoPedido = await CriarPedidoERetornarCodigo();
        var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 2, ValorAprovado = 20, Pedido = codigoPedido };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Single(resposta.Status);
        Assert.Equal(StatusConstants.AprovadoQtdAMenor, resposta.Status[0]);
    }

    [Fact]
    public async Task Dado_status_reprovado_quando_post_status_entao_retorna_reprovado()
    {
        var codigoPedido = await CriarPedidoERetornarCodigo();
        var requisicao = new StatusRequisicaoDto { Status = "REPROVADO", ItensAprovados = 0, ValorAprovado = 0, Pedido = codigoPedido };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Single(resposta.Status);
        Assert.Equal(StatusConstants.Reprovado, resposta.Status[0]);
    }

    [Fact]
    public async Task Dado_pedido_inexistente_quando_post_status_entao_retorna_codigo_pedido_invalido()
    {
        var requisicao = new StatusRequisicaoDto { Status = "APROVADO", ItensAprovados = 3, ValorAprovado = 20, Pedido = "123456-N" };

        var response = await _client.PostAsJsonAsync("/api/status", requisicao);

        response.EnsureSuccessStatusCode();
        var resposta = await response.Content.ReadFromJsonAsync<StatusRespostaDto>();
        Assert.NotNull(resposta);
        Assert.Equal("123456-N", resposta.Pedido);
        Assert.Single(resposta.Status);
        Assert.Equal(StatusConstants.CodigoPedidoInvalido, resposta.Status[0]);
    }
}
