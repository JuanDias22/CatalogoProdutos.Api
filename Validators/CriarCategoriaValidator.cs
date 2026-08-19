using CatalogoProdutos.Api.DTOs.Categorias;
using FluentValidation;

namespace CatalogoProdutos.Api.Validators;

public class CriarCategoriaValidator
    : AbstractValidator<CriarCategoriaDto>
{
    public CriarCategoriaValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage("O nome da categoria é obrigatório.")
            .MinimumLength(3)
            .WithMessage("O nome da categoria deve ter no mínimo 3 caracteres.");
    }
}