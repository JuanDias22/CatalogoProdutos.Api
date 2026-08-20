using CatalogoProdutos.Api.DTOs.Produtos;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoProdutos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;
    private readonly IValidator<CriarProdutoDto> _criarValidator;
    private readonly IValidator<AtualizarProdutoDto> _atualizarValidator;

    public ProdutosController(
        IProdutoService produtoService,
        IValidator<CriarProdutoDto> criarValidator,
        IValidator<AtualizarProdutoDto> atualizarValidator)
    {
        _produtoService = produtoService;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        CriarProdutoDto dto)
    {
        var validationResult = await _criarValidator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var produto = await _produtoService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = produto.Id },
            produto);
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
    {
        var produtos = await _produtoService.GetAllAsync();

        return Ok(produtos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var produto = await _produtoService.GetByIdAsync(id);

        if (produto is null)
        {
            throw new NotFoundException(
                "Produto não encontrado.");
        }

        return Ok(produto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(
        int id,
        AtualizarProdutoDto dto,
        [FromQuery] bool permitirEstoqueAbaixoDoMinimo = false)
    {
        var validationResult = await _atualizarValidator
            .ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var produto = await _produtoService.UpdateAsync(
            id,
            dto,
            permitirEstoqueAbaixoDoMinimo);

        return Ok(produto);
    }

    [HttpGet("{id:int}/categorias")]
    public async Task<IActionResult> ObterCategorias(int id)
    {
        var categorias = await _produtoService
            .GetCategoriasByProdutoIdAsync(id);

        return Ok(categorias);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _produtoService.DeleteAsync(id);

        return NoContent();
    }
}