using Mapster;
using MediatR;
using MicroShop.Catalog.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Features.Products;

/// <summary>Batch lookup used by the gRPC endpoint. Reads straight from PostgreSQL: stock must never be served stale.</summary>
public sealed record GetProductsByIdsQuery(IReadOnlyCollection<Guid> Ids) : IRequest<IReadOnlyList<ProductDto>>;

public sealed class GetProductsByIdsHandler(CatalogDbContext db)
    : IRequestHandler<GetProductsByIdsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsByIdsQuery query, CancellationToken cancellationToken)
    {
        var ids = query.Ids.ToArray();
        var products = await db.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(cancellationToken);

        return products.Adapt<List<ProductDto>>();
    }
}
