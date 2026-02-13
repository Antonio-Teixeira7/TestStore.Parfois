using System.ComponentModel.DataAnnotations;

namespace TestStore.Parfois.Application.Pedido;

public class ItemPedidoDto
{
	[Required(AllowEmptyStrings = false, ErrorMessage = "A descrição do item é obrigatória.")]
	public string Descricao { get; set; }

	[Range(0.01, double.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero.")]
	public decimal PrecoUnitario { get; set; }

	[Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
	public int Qtd { get; set; }
}

public class CriarPedidoDto
{
	[Required(ErrorMessage = "O pedido deve conter pelo menos um item.")]
	[MinLength(1, ErrorMessage = "O pedido deve conter pelo menos um item.")]
	public List<ItemPedidoDto> Itens { get; set; }
}

public class AtualizarPedidoDto
{
	[Required(ErrorMessage = "O pedido deve conter pelo menos um item.")]
	[MinLength(1, ErrorMessage = "O pedido deve conter pelo menos um item.")]
	public List<ItemPedidoDto> Itens { get; set; }
}

public class PedidoDto
{
	public string Pedido { get; set; }
	public List<ItemPedidoDto> Itens { get; set; }
}

public class StatusRequisicaoDto
{
	[Required(AllowEmptyStrings = false, ErrorMessage = "O status é obrigatório.")]
	public string Status { get; set; }
	[Range(0, int.MaxValue, ErrorMessage = "A quantidade de itens aprovados deve ser zero ou positiva.")]
	public int ItensAprovados { get; set; }
	[Range(0, double.MaxValue, ErrorMessage = "O valor aprovado deve ser zero ou positivo.")]
	public decimal ValorAprovado { get; set; }
	[Required(AllowEmptyStrings = false, ErrorMessage = "O código do pedido é obrigatório.")]
	public string Pedido { get; set; }
}

public class StatusRespostaDto
{
	public string Pedido { get; set; }
	public List<string> Status { get; set; }
}
