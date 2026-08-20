using CatalogoProdutos.Api.DTOs.Produtos;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services.Interfaces;
using CatalogoProdutos.Api.DTOs.Categorias;

namespace CatalogoProdutos.Api.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProdutoService(
        IProdutoRepository produtoRepository,
        ICategoriaRepository categoriaRepository)
    {
        _produtoRepository = produtoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<ProdutoResponseDto>> GetAllAsync()
    {
        var produtos = await _produtoRepository.GetAllAsync();

        return produtos.Select(MapToResponse);
    }

    public async Task<ProdutoResponseDto?> GetByIdAsync(int id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);

        return produto is null
            ? null
            : MapToResponse(produto);
    }

    public async Task<IEnumerable<ProdutoResponseDto>> GetByCategoriaIdAsync(
        int categoriaId)
    {
        var produtos = await _produtoRepository
            .GetByCategoriaIdAsync(categoriaId);

        return produtos.Select(MapToResponse);
    }

    public async Task<ProdutoResponseDto> CreateAsync(
        CriarProdutoDto dto)
    {
        var categoria = await _categoriaRepository
            .GetByIdAsync(dto.CategoriaId);

        if (categoria is null)
        {
            throw new BusinessException(
                "A categoria informada não existe.");
        }

        var produtoExistente = await _produtoRepository
            .GetByNameAsync(dto.Nome);

        if (produtoExistente is not null)
        {
            throw new BusinessException(
                "Já existe um produto com esse nome.");
        }

        var produto = new Produto
        {
            Nome = dto.Nome,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            CategoriaId = dto.CategoriaId
        };

        await _produtoRepository.AddAsync(produto);

        produto.Categoria = categoria;

        return MapToResponse(produto);
    }

    public async Task<ProdutoResponseDto> UpdateAsync(
        int id,
        AtualizarProdutoDto dto,
        bool permitirEstoqueAbaixoDoMinimo)
    {
        var produtoExistente = await _produtoRepository
            .GetByIdAsync(id);

        if (produtoExistente is null)
        {
            throw new NotFoundException(
                "Produto não encontrado.");
        }

        var categoria = await _categoriaRepository
            .GetByIdAsync(dto.CategoriaId);

        if (categoria is null)
        {
            throw new BusinessException(
                "A categoria informada não existe.");
        }

        var produtoComMesmoNome = await _produtoRepository
            .GetByNameAsync(dto.Nome);

        if (produtoComMesmoNome is not null &&
            produtoComMesmoNome.Id != id)
        {
            throw new BusinessException(
                "Já existe outro produto com esse nome.");
        }

        if (!permitirEstoqueAbaixoDoMinimo &&
            dto.Estoque < 5)
        {
            throw new BusinessException(
                "O estoque não pode ser inferior a 5 unidades.");
        }

        produtoExistente.Nome = dto.Nome;
        produtoExistente.Preco = dto.Preco;
        produtoExistente.Estoque = dto.Estoque;
        produtoExistente.CategoriaId = dto.CategoriaId;
        produtoExistente.Categoria = categoria;

        await _produtoRepository.UpdateAsync(produtoExistente);

        return MapToResponse(produtoExistente);
    }

    public async Task<IEnumerable<CategoriaResponseDto>>
    GetCategoriasByProdutoIdAsync(int produtoId)
    {
        var produto = await _produtoRepository.GetByIdAsync(produtoId);

        if (produto is null)
        {
            throw new NotFoundException(
                "Produto não encontrado.");
        }

        if (produto.Categoria is null)
        {
            return Enumerable.Empty<CategoriaResponseDto>();
        }

        return new[]
        {
        new CategoriaResponseDto
        {
            Id = produto.Categoria.Id,
            Nome = produto.Categoria.Nome
        }
    };
    }

    public async Task DeleteAsync(int id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);

        if (produto is null)
        {
            throw new NotFoundException(
                "Produto não encontrado.");
        }

        if (produto.Estoque > 0)
        {
            throw new BusinessException(
                "Não é possível remover um produto com estoque maior que zero.");
        }

        await _produtoRepository.DeleteAsync(produto);
    }

    private static ProdutoResponseDto MapToResponse(
        Produto produto)
    {
        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome ?? string.Empty
        };
    }
}