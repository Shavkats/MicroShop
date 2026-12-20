using FluentValidation;
using Mapster;
using MediatR;
using MicroShop.Catalog.Api.Domain;
using MicroShop.Catalog.Api.Infrastructure;

namespace MicroShop.Catalog.Api.Features.Products;

public sealed record CreateProductCommand(string Name, string? Description, decimal Price, int StockQuantity)
    : IRequest<ProductDto>;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Price).GreaterThan(0)
            .Must(price => decimal.Round(price, 2) == price).WithMessage("Price can have at most 2 decimal places.");
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateProductHandler(CatalogDbContext db) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = command.Adapt<Product>();
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return product.Adapt<ProductDto>();
    }
}
