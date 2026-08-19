namespace CatalogoProdutos.Api.Models;

public class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;
}