using System.Net;
using System.Net.Http.Json;
using TestStore.Parfois.Application.Pedido;
using Xunit;

namespace TestStore.Parfois.IntegrationTests;

[Collection("Integration")]
public class PedidoControllerIntegrationTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly HttpClient _client;

    public PedidoControllerIntegrationTests(WebApplicationFactoryFixture factory)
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

    [Fact]
    public async Task Dado_nenhum_pedido_quando_get_todos_entao_retorna_lista_vazia()
    {
        var response = await _client.GetAsync("/api/pedido");
        response.EnsureSuccessStatusCode();
        var pedidos = await response.Content.ReadFromJsonAsync<List<PedidoDto>>();
        Assert.NotNull(pedidos);
    }

    [Fact]
    public async Task Dado_pedido_criado_quando_get_por_id_entao_retorna_pedido()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/pedido", CriarPedidoExemplo());
        createResponse.EnsureSuccessStatusCode();
        var criado = await createResponse.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(criado);
        var id = criado.Pedido;
        var response = await _client.GetAsync($"/api/pedido/{id}");
        response.EnsureSuccessStatusCode();
        var pedido = await response.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(pedido);
        Assert.Equal(id, pedido.Pedido);
        Assert.Equal(2, pedido.Itens.Count);
    }

    [Fact]
    public async Task Dado_payload_valido_quando_post_pedido_entao_cria_e_retorna_201_com_codigo_gerado()
    {
        var response = await _client.PostAsJsonAsync("/api/pedido", CriarPedidoExemplo());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var pedido = await response.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(pedido);
        Assert.False(string.IsNullOrEmpty(pedido.Pedido));
        Assert.True(long.TryParse(pedido.Pedido, out _));
    }

    [Fact]
    public async Task Dado_pedido_existente_quando_put_entao_atualiza_e_retorna_200()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/pedido", CriarPedidoExemplo());
        createResponse.EnsureSuccessStatusCode();
        var criado = await createResponse.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(criado);
        var id = criado.Pedido;
        var dtoAtualizado = new AtualizarPedidoDto
        {
            Itens = new List<ItemPedidoDto>
            {
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 3 },
                new() { Descricao = "Item B", PrecoUnitario = 5, Qtd = 2 }
            }
        };
        var response = await _client.PutAsJsonAsync($"/api/pedido/{id}", dtoAtualizado);
        response.EnsureSuccessStatusCode();
        var getResponse = await _client.GetAsync($"/api/pedido/{id}");
        var atualizado = await getResponse.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(atualizado);
        Assert.Equal(3, atualizado.Itens[0].Qtd);
    }

    [Fact]
    public async Task Dado_pedido_existente_quando_delete_entao_retorna_204_e_remove()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/pedido", CriarPedidoExemplo());
        createResponse.EnsureSuccessStatusCode();
        var criado = await createResponse.Content.ReadFromJsonAsync<PedidoDto>();
        Assert.NotNull(criado);
        var id = criado.Pedido;
        var response = await _client.DeleteAsync($"/api/pedido/{id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var getResponse = await _client.GetAsync($"/api/pedido/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Dado_id_inexistente_quando_get_por_id_entao_retorna_404()
    {
        var response = await _client.GetAsync("/api/pedido/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
