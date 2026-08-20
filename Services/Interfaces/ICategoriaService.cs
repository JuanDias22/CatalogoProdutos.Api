using CatalogoProdutos.Api.DTOs.Categorias;
using CatalogoProdutos.Api.DTOs.Produtos;

namespace CatalogoProdutos.Api.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();

    Task<CategoriaResponseDto?> GetByIdAsync(int id);

    Task<CategoriaResponseDto> CreateAsync(CriarCategoriaDto dto);

    Task DeleteAsync(int id);

    Task<IEnumerable<ProdutoResponseDto>> GetProdutosByCategoriaIdAsync(
        int categoriaId);
}