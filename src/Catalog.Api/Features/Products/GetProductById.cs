using Mapster;
using MediatR;
using MicroShop.Catalog.Api.Caching;
using MicroShop.Catalog.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Features.Products;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;

public sealed class GetProductByIdHandler(CatalogDbContext db, ProductCache cache)
    : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync(query.Id, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == query.Id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var dto = product.Adapt<ProductDto>();
        await cache.SetAsync(dto, cancellationToken);
        return dto;
    }
}
