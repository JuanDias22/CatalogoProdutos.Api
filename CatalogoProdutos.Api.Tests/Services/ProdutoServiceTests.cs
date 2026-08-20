using CatalogoProdutos.Api.DTOs.Produtos;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services;
using Moq;

namespace CatalogoProdutos.Api.Tests.Services;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;

    private readonly ProdutoService _service;

    public ProdutoServiceTests()
    {
        _produtoRepositoryMock = new Mock<IProdutoRepository>();
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();

        _service = new ProdutoService(
            _produtoRepositoryMock.Object,
            _categoriaRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_DeveCriarProduto()
    {        
        var categoria = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var dto = new CriarProdutoDto
        {
            Nome = "Monitor LG Ultragear",
            Preco = 550,
            Estoque = 10,
            CategoriaId = 1
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoria);

        _produtoRepositoryMock
            .Setup(x => x.GetByNameAsync("Monitor LG Ultragear"))
            .ReturnsAsync((Produto?)null);
                
        var resultado = await _service.CreateAsync(dto);
                
        Assert.NotNull(resultado);
        Assert.Equal("Monitor LG Ultragear", resultado.Nome);
        Assert.Equal(550, resultado.Preco);
        Assert.Equal(10, resultado.Estoque);
        Assert.Equal(1, resultado.CategoriaId);

        _produtoRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Produto>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DeveFalharQuandoCategoriaNaoExistir()
    {
        var dto = new CriarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 999
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Categoria?)null);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));

        Assert.Equal(
            "A categoria informada não existe.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_DeveFalharQuandoProdutoJaExistir()
    {
        var categoria = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var produtoExistente = new Produto
        {
            Id = 10,
            Nome = "Notebook Dell",
            Preco = 3000,
            Estoque = 5,
            CategoriaId = 1
        };

        var dto = new CriarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoria);

        _produtoRepositoryMock
            .Setup(x => x.GetByNameAsync("Notebook Dell"))
            .ReturnsAsync(produtoExistente);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));

        Assert.Equal(
            "Já existe um produto com esse nome.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DeveFalharComEstoqueAbaixoDoMinimo()
    {
        var categoria = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var produto = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1,
            Categoria = categoria
        };

        var dto = new AtualizarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 3,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produto);

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoria);

        _produtoRepositoryMock
            .Setup(x => x.GetByNameAsync("Notebook Dell"))
            .ReturnsAsync(produto);
        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()), Times.Never);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.UpdateAsync(1, dto, false));

        Assert.Equal(
            "O estoque não pode ser inferior a 5 unidades.",
            exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_DevePermitirEstoqueAbaixoDoMinimoQuandoAutorizado()
    {
        var categoria = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var produto = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1,
            Categoria = categoria
        };

        var dto = new AtualizarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 3,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produto);

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoria);

        _produtoRepositoryMock
            .Setup(x => x.GetByNameAsync("Notebook Dell"))
            .ReturnsAsync(produto);

        var resultado = await _service.UpdateAsync(
            1,
            dto,
            true);

        Assert.Equal(3, resultado.Estoque);

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeveFalharQuandoProdutoPossuirEstoque()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produto);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.DeleteAsync(1));

        Assert.Equal(
            "Não é possível remover um produto com estoque maior que zero.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DeveFalharQuandoProdutoNaoExistir()
    {
        var dto = new AtualizarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Produto?)null);

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(1, dto, false));

        Assert.Equal(
            "Produto não encontrado.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DeveFalharQuandoCategoriaNaoExistir()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1
        };

        var dto = new AtualizarProdutoDto
        {
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 999
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produto);

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Categoria?)null);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.UpdateAsync(1, dto, false));

        Assert.Equal(
            "A categoria informada não existe.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DeveFalharQuandoOutroProdutoPossuirMesmoNome()
    {
        var categoria = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var produtoAtual = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1,
            Categoria = categoria
        };

        var outroProduto = new Produto
        {
            Id = 2,
            Nome = "Monitor LG",
            Preco = 1500,
            Estoque = 10,
            CategoriaId = 1
        };

        var dto = new AtualizarProdutoDto
        {
            Nome = "Monitor LG",
            Preco = 3500,
            Estoque = 10,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produtoAtual);

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoria);

        _produtoRepositoryMock
            .Setup(x => x.GetByNameAsync("Monitor LG"))
            .ReturnsAsync(outroProduto);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.UpdateAsync(1, dto, false));

        Assert.Equal(
            "Já existe outro produto com esse nome.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeveFalharQuandoProdutoNaoExistir()
    {
        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Produto?)null);

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(999));

        Assert.Equal(
            "Produto não encontrado.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Produto>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeveExcluirProdutoQuandoEstoqueForZero()
    {
        var produto = new Produto
        {
            Id = 1,
            Nome = "Notebook Dell",
            Preco = 3500,
            Estoque = 0,
            CategoriaId = 1
        };

        _produtoRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(produto);

        await _service.DeleteAsync(1);

        _produtoRepositoryMock.Verify(
            x => x.DeleteAsync(produto),
            Times.Once);
    }


}