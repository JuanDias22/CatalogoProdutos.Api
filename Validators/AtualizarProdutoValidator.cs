using CatalogoProdutos.Api.DTOs.Produtos;
using FluentValidation;

namespace CatalogoProdutos.Api.Validators;

public class AtualizarProdutoValidator
    : AbstractValidator<AtualizarProdutoDto>
{
    public AtualizarProdutoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage("O nome do produto é obrigatório.")
            .MinimumLength(3)
            .WithMessage("O nome do produto deve ter no mínimo 3 caracteres.");

        RuleFor(x => x.Preco)
            .GreaterThan(0)
            .WithMessage("O preço deve ser maior que zero.");

        RuleFor(x => x.Estoque)
            .GreaterThan(0)
            .WithMessage("O estoque deve ser maior que zero.");

        RuleFor(x => x.CategoriaId)
            .GreaterThan(0)
            .WithMessage("A categoria deve ser informada.");
    }
}