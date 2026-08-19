using CatalogoProdutos.Api.Models;

namespace CatalogoProdutos.Api.Repositories.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> GetAllAsync();

    Task<Produto?> GetByIdAsync(int id);

    Task<Produto?> GetByNameAsync(string nome);

    Task<IEnumerable<Produto>> GetByCategoriaIdAsync(int categoriaId);

    Task AddAsync(Produto produto);

    Task UpdateAsync(Produto produto);

    Task DeleteAsync(Produto produto);
}