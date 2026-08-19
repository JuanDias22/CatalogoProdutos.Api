using CatalogoProdutos.Api.DTOs.Categorias;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services.Interfaces;

namespace CatalogoProdutos.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(
        ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync()
    {
        var categorias = await _categoriaRepository.GetAllAsync();

        return categorias.Select(MapToResponse);
    }

    public async Task<CategoriaResponseDto?> GetByIdAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);

        return categoria is null
            ? null
            : MapToResponse(categoria);
    }

    public async Task<CategoriaResponseDto> CreateAsync(
        CriarCategoriaDto dto)
    {
        var categoriaExistente = await _categoriaRepository
            .GetByNameAsync(dto.Nome);

        if (categoriaExistente is not null)
        {
            throw new BusinessException(
                "Já existe uma categoria com esse nome.");
        }

        var categoria = new Categoria
        {
            Nome = dto.Nome
        };

        await _categoriaRepository.AddAsync(categoria);

        return MapToResponse(categoria);
    }

    public async Task DeleteAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);

        if (categoria is null)
        {
            throw new NotFoundException(
                "Categoria não encontrada.");
        }

        await _categoriaRepository.DeleteAsync(categoria);
    }

    private static CategoriaResponseDto MapToResponse(
        Categoria categoria)
    {
        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome
        };
    }
}