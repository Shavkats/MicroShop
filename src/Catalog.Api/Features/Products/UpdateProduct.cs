using FluentValidation;
using MediatR;
using MicroShop.Catalog.Api.Caching;
using MicroShop.Catalog.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Features.Products;

/// <summary>HTTP body for PUT /products/{id}; the id comes from the route.</summary>
public sealed record UpdateProductRequest(string Name, string? Description, decimal Price, int StockQuantity);

public sealed record UpdateProductCommand(Guid Id, string Name, string? Description, decimal Price, int StockQuantity)
    : IRequest<bool>;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Price).GreaterThan(0)
            .Must(price => decimal.Round(price, 2) == price).WithMessage("Price can have at most 2 decimal places.");
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateProductHandler(CatalogDbContext db, ProductCache cache)
    : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        product.Name = command.Name;
        product.Description = command.Description;
        product.Price = command.Price;
        product.StockQuantity = command.StockQuantity;

        // A DbUpdateConcurrencyException (xmin changed underneath us) becomes HTTP 409 via ConcurrencyExceptionHandler.
        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(command.Id, cancellationToken);
        return true;
    }
}