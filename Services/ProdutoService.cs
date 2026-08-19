using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services.Interfaces;
using CatalogoProdutos.Api.Exceptions;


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

    public async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _produtoRepository.GetAllAsync();
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        return await _produtoRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Produto>> GetByCategoriaIdAsync(int categoriaId)
    {
        return await _produtoRepository.GetByCategoriaIdAsync(categoriaId);
    }

    public async Task<Produto> CreateAsync(Produto produto)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(produto.CategoriaId);

        if (categoria is null)
        {
            throw new BusinessException(
                "A categoria informada não existe.");            
        }

        var produtoExistente = await _produtoRepository
            .GetByNameAsync(produto.Nome);

        if (produtoExistente is not null)
        {
            throw new BusinessException(
                "Já existe um produto com esse nome.");
        }

        await _produtoRepository.AddAsync(produto);

        return produto;
    }

    public async Task<Produto> UpdateAsync(
        int id,
        Produto produto,
        bool permitirEstoqueAbaixoDoMinimo)
    {
        var produtoExistente = await _produtoRepository.GetByIdAsync(id);

        if (produtoExistente is null)
        {
            throw new NotFoundException(
                "Produto não encontrado.");
        }

        var categoria = await _categoriaRepository
            .GetByIdAsync(produto.CategoriaId);

        if (categoria is null)
        {
            throw new InvalidOperationException(
                "A categoria informada não existe.");
        }

        var produtoComMesmoNome = await _produtoRepository
            .GetByNameAsync(produto.Nome);

        if (produtoComMesmoNome is not null &&
            produtoComMesmoNome.Id != id)
        {
            throw new InvalidOperationException(
                "Já existe outro produto com esse nome.");
        }

        if (!permitirEstoqueAbaixoDoMinimo &&
            produto.Estoque < 5)
        {
            throw new BusinessException(
                "O estoque não pode ser inferior a 5 unidades.");
        }

        produtoExistente.Nome = produto.Nome;
        produtoExistente.Preco = produto.Preco;
        produtoExistente.Estoque = produto.Estoque;
        produtoExistente.CategoriaId = produto.CategoriaId;

        await _produtoRepository.UpdateAsync(produtoExistente);

        return produtoExistente;
    }

    public async Task DeleteAsync(int id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);

        if (produto is null)
        {
            throw new KeyNotFoundException(
                "Produto não encontrado.");
        }

        if (produto.Estoque > 0)
        {
            throw new BusinessException(
                "Não é possível remover um produto com estoque maior que zero.");
        }

        await _produtoRepository.DeleteAsync(produto);
    }
}