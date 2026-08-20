using CatalogoProdutos.Api.DTOs.Categorias;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services.Interfaces;
using CatalogoProdutos.Api.DTOs.Produtos;

namespace CatalogoProdutos.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IProdutoRepository _produtoRepository;

    public CategoriaService(
    ICategoriaRepository categoriaRepository,
    IProdutoRepository produtoRepository)
    {
        _categoriaRepository = categoriaRepository;
        _produtoRepository = produtoRepository;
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

    public async Task<IEnumerable<ProdutoResponseDto>>
    GetProdutosByCategoriaIdAsync(int categoriaId)
    {
        var categoria = await _categoriaRepository
            .GetByIdAsync(categoriaId);

        if (categoria is null)
        {
            throw new NotFoundException(
                "Categoria não encontrada.");
        }

        var produtos = await _produtoRepository
            .GetByCategoriaIdAsync(categoriaId);

        return produtos.Select(produto => new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = categoria.Nome
        });
    }

    public async Task DeleteAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);

        if (categoria is null)
        {
            throw new NotFoundException(
                "Categoria não encontrada.");
        }

        if (categoria.Nome == "Sem Categoria")
        {
            throw new BusinessException(
                "A categoria padrão não pode ser removida.");
        }

        var categoriaPadrao = await _categoriaRepository
            .GetByNameAsync("Sem Categoria");

        if (categoriaPadrao is null)
        {
            throw new BusinessException(
                "A categoria padrão não está disponível.");
        }

        var produtos = await _produtoRepository
            .GetByCategoriaIdAsync(id);

        foreach (var produto in produtos)
        {
            produto.CategoriaId = categoriaPadrao.Id;
            produto.Categoria = categoriaPadrao;

            await _produtoRepository.UpdateAsync(produto);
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