using System.Text.Json;
using MicroShop.Catalog.Api.Features.Products;
using Microsoft.Extensions.Caching.Distributed;

namespace MicroShop.Catalog.Api.Caching;

/// <summary>
/// Cache-aside for products using Redis. Cache failures are logged and ignored,
/// allowing the application to fall back to the database.
/// </summary>

public sealed class ProductCache(IDistributedCache cache, ILogger<ProductCache> logger)
{
    private static readonly DistributedCacheEntryOptions EntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
    };

    private static string Key(Guid id) => $"product:{id}";

    public async Task<ProductDto?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var json = await cache.GetStringAsync(Key(id), cancellationToken);
            return json is null ? null : JsonSerializer.Deserialize<ProductDto>(json);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache read failed for product {ProductId}; using the database", id);
            return null;
        }
    }

    public async Task SetAsync(ProductDto product, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetStringAsync(Key(product.Id), JsonSerializer.Serialize(product), EntryOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache write failed for product {ProductId}", product.Id);
        }
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await cache.RemoveAsync(Key(id), cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache eviction failed for product {ProductId}", id);
        }
    }
}