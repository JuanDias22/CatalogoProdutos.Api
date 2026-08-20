using CatalogoProdutos.Api.DTOs.Categorias;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services;
using Moq;

namespace CatalogoProdutos.Api.Tests.Services;

public class CategoriaServiceTests
{
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly Mock<IProdutoRepository> _produtoRepositoryMock;

    private readonly CategoriaService _service;

    public CategoriaServiceTests()
    {
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();
        _produtoRepositoryMock = new Mock<IProdutoRepository>();

        _service = new CategoriaService(
            _categoriaRepositoryMock.Object,
            _produtoRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_DeveCriarCategoria()
    {
        var dto = new CriarCategoriaDto
        {
            Nome = "Eletrônicos"
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByNameAsync("Eletrônicos"))
            .ReturnsAsync((Categoria?)null);

        var resultado = await _service.CreateAsync(dto);

        Assert.NotNull(resultado);
        Assert.Equal("Eletrônicos", resultado.Nome);

        _categoriaRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Categoria>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DeveFalharQuandoCategoriaJaExistir()
    {
        var categoriaExistente = new Categoria
        {
            Id = 1,
            Nome = "Eletrônicos"
        };

        var dto = new CriarCategoriaDto
        {
            Nome = "Eletrônicos"
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByNameAsync("Eletrônicos"))
            .ReturnsAsync(categoriaExistente);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));

        Assert.Equal(
            "Já existe uma categoria com esse nome.",
            exception.Message);

        _categoriaRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Categoria>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeveFalharQuandoCategoriaNaoExistir()
    {
        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Categoria?)null);

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(999));

        Assert.Equal(
            "Categoria não encontrada.",
            exception.Message);

        _categoriaRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Categoria>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeveFalharAoExcluirSemCategoria()
    {
        var categoriaPadrao = new Categoria
        {
            Id = 1,
            Nome = "Sem Categoria"
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(categoriaPadrao);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.DeleteAsync(1));

        Assert.Equal(
            "A categoria padrão não pode ser removida.",
            exception.Message);

        _categoriaRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Categoria>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeveMoverProdutosParaSemCategoria()
    {
        var categoria = new Categoria
        {
            Id = 2,
            Nome = "Eletrônicos"
        };

        var categoriaPadrao = new Categoria
        {
            Id = 1,
            Nome = "Sem Categoria"
        };

        var produtos = new List<Produto>
        {
            new()
            {
                Id = 1,
                Nome = "Notebook",
                Preco = 3500,
                Estoque = 10,
                CategoriaId = 2,
                Categoria = categoria
            },
            new()
            {
                Id = 2,
                Nome = "Monitor",
                Preco = 1500,
                Estoque = 5,
                CategoriaId = 2,
                Categoria = categoria
            }
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(2))
            .ReturnsAsync(categoria);

        _categoriaRepositoryMock
            .Setup(x => x.GetByNameAsync("Sem Categoria"))
            .ReturnsAsync(categoriaPadrao);

        _produtoRepositoryMock
            .Setup(x => x.GetByCategoriaIdAsync(2))
            .ReturnsAsync(produtos);

        await _service.DeleteAsync(2);

        Assert.All(
            produtos,
            produto =>
            {
                Assert.Equal(1, produto.CategoriaId);
                Assert.Equal(categoriaPadrao, produto.Categoria);
            });

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Exactly(2));

        _categoriaRepositoryMock.Verify(
            x => x.DeleteAsync(categoria),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeveFalharQuandoSemCategoriaNaoEstiverDisponivel()
    {
        var categoria = new Categoria
        {
            Id = 2,
            Nome = "Eletrônicos"
        };

        _categoriaRepositoryMock
            .Setup(x => x.GetByIdAsync(2))
            .ReturnsAsync(categoria);

        _categoriaRepositoryMock
            .Setup(x => x.GetByNameAsync("Sem Categoria"))
            .ReturnsAsync((Categoria?)null);

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _service.DeleteAsync(2));

        Assert.Equal(
            "A categoria padrão não está disponível.",
            exception.Message);

        _produtoRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Produto>()),
            Times.Never);

        _categoriaRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Categoria>()),
            Times.Never);
    }
}