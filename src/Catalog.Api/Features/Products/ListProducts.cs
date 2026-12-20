using FluentValidation;
using Mapster;
using MediatR;
using MicroShop.Catalog.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Features.Products;

public sealed record ListProductsQuery(int Page, int PageSize, string? Search) : IRequest<PagedResult<ProductDto>>;

public sealed class ListProductsQueryValidator : AbstractValidator<ListProductsQuery>
{
    public ListProductsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100);
    }
}

public sealed class ListProductsHandler(CatalogDbContext db)
    : IRequestHandler<ListProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(ListProductsQuery query, CancellationToken cancellationToken)
    {
        var products = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            products = products.Where(p => EF.Functions.ILike(p.Name, pattern));
        }

        var total = await products.CountAsync(cancellationToken);
        var page = await products
            .OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(page.Adapt<List<ProductDto>>(), query.Page, query.PageSize, total);
    }
}
