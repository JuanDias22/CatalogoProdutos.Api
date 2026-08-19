using CatalogoProdutos.Api.DTOs.Produtos;

namespace CatalogoProdutos.Api.Services.Interfaces;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponseDto>> GetAllAsync();

    Task<ProdutoResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<ProdutoResponseDto>> GetByCategoriaIdAsync(int categoriaId);

    Task<ProdutoResponseDto> CreateAsync(CriarProdutoDto dto);

    Task<ProdutoResponseDto> UpdateAsync(
        int id,
        AtualizarProdutoDto dto,
        bool permitirEstoqueAbaixoDoMinimo);

    Task DeleteAsync(int id);
}