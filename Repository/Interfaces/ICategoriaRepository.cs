using CatalogoProdutos.Api.Models;

namespace CatalogoProdutos.Api.Repositories.Interfaces;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> GetAllAsync();

    Task<Categoria?> GetByIdAsync(int id);

    Task<Categoria?> GetByNameAsync(string nome);

    Task AddAsync(Categoria categoria);

    Task UpdateAsync(Categoria categoria);

    Task DeleteAsync(Categoria categoria);
}