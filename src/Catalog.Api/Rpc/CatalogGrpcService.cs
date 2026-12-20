using System.Globalization;
using Grpc.Core;
using MediatR;
using MicroShop.Catalog.Api.Features.Products;
using MicroShop.Contracts.Rpc;

namespace MicroShop.Catalog.Api.Rpc;

/// <summary>Synchronous product lookup for other services (Ordering validates items and reads prices here).</summary>
public sealed class CatalogGrpcService(ISender sender) : CatalogGrpc.CatalogGrpcBase
{
    public override async Task<GetProductsReply> GetProducts(GetProductsRequest request, ServerCallContext context)
    {
        var ids = new List<Guid>(request.ProductIds.Count);
        foreach (var raw in request.ProductIds)
        {
            if (!Guid.TryParse(raw, out var id))
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, $"'{raw}' is not a valid product id."));
            }

            ids.Add(id);
        }

        var products = await sender.Send(new GetProductsByIdsQuery(ids), context.CancellationToken);

        var reply = new GetProductsReply();
        reply.Products.AddRange(products.Select(p => new ProductInfo
        {
            Id = p.Id.ToString(),
            Name = p.Name,
            Price = p.Price.ToString(CultureInfo.InvariantCulture),
            StockQuantity = p.StockQuantity,
        }));
        return reply;
    }
}