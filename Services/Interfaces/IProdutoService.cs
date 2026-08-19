using CatalogoProdutos.Api.Models;

namespace CatalogoProdutos.Api.Services.Interfaces;

public interface IProdutoService
{
    Task<IEnumerable<Produto>> GetAllAsync();

    Task<Produto?> GetByIdAsync(int id);

    Task<IEnumerable<Produto>> GetByCategoriaIdAsync(int categoriaId);

    Task<Produto> CreateAsync(Produto produto);

    Task<Produto> UpdateAsync(int id, Produto produto, bool permitirEstoqueAbaixoDoMinimo);

    Task DeleteAsync(int id);
}