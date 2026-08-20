using CatalogoProdutos.Api.DTOs.Produtos;
using CatalogoProdutos.Api.DTOs.Categorias;

namespace CatalogoProdutos.Api.Services.Interfaces;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponseDto>> GetAllAsync();

    Task<ProdutoResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<ProdutoResponseDto>> GetByCategoriaIdAsync(int categoriaId);

    Task<IEnumerable<CategoriaResponseDto>> GetCategoriasByProdutoIdAsync(int produtoId);

    Task<ProdutoResponseDto> CreateAsync(CriarProdutoDto dto);

    Task<ProdutoResponseDto> UpdateAsync(
        int id,
        AtualizarProdutoDto dto,
        bool permitirEstoqueAbaixoDoMinimo);

    Task DeleteAsync(int id);
}