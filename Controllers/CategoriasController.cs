using CatalogoProdutos.Api.DTOs.Categorias;
using CatalogoProdutos.Api.Exceptions;
using CatalogoProdutos.Api.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoProdutos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;
    private readonly IValidator<CriarCategoriaDto> _validator;

    public CategoriasController(
        ICategoriaService categoriaService,
        IValidator<CriarCategoriaDto> validator)
    {
        _categoriaService = categoriaService;
        _validator = validator;
    }

    /// <summary>
    /// Cria uma nova categoria.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Criar(
        CriarCategoriaDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var categoria = await _categoriaService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = categoria.Id },
            categoria);
    }

    /// <summary>
    /// Retorna todas as categorias.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ObterTodas()
    {
        var categorias = await _categoriaService.GetAllAsync();

        return Ok(categorias);
    }

    /// <summary>
    /// Retorna uma categoria pelo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var categoria = await _categoriaService.GetByIdAsync(id);

        if (categoria is null)
        {
            throw new NotFoundException(
                "Categoria não encontrada.");
        }

        return Ok(categoria);
    }

    /// <summary>
    /// Retorna uma categoria pelo ID.
    /// </summary>
    [HttpGet("{id:int}/produtos")]
    public async Task<IActionResult> ObterProdutos(int id)
    {
        var produtos = await _categoriaService
            .GetProdutosByCategoriaIdAsync(id);

        return Ok(produtos);
    }

    /// <summary>
    /// Remove uma categoria.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _categoriaService.DeleteAsync(id);

        return NoContent();
    }

}