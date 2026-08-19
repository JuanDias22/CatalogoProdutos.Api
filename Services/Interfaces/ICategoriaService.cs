using CatalogoProdutos.Api.DTOs.Categorias;

namespace CatalogoProdutos.Api.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();

    Task<CategoriaResponseDto?> GetByIdAsync(int id);

    Task<CategoriaResponseDto> CreateAsync(CriarCategoriaDto dto);

    Task DeleteAsync(int id);
}