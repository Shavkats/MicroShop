using MediatR;
using MicroShop.Catalog.Api.Caching;
using MicroShop.Catalog.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Features.Products;

public sealed record DeleteProductCommand(Guid Id) : IRequest<bool>;

public sealed class DeleteProductHandler(CatalogDbContext db, ProductCache cache)
    : IRequestHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var deleted = await db.Products.Where(p => p.Id == command.Id).ExecuteDeleteAsync(cancellationToken);
        if (deleted == 0)
        {
            return false;
        }

        await cache.RemoveAsync(command.Id, cancellationToken);
        return true;
    }
}