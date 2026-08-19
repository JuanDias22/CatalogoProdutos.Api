namespace CatalogoProdutos.Api.DTOs.Produtos;

public class AtualizarProdutoDto
{
    public string Nome { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public int CategoriaId { get; set; }
}