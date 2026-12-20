using MassTransit;
using MicroShop.Catalog.Api.Caching;
using MicroShop.Catalog.Api.Domain;
using MicroShop.Catalog.Api.Infrastructure;
using MicroShop.Contracts;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Messaging;

/// <summary>
/// Reserves stock for placed orders. Handles duplicate deliveries idempotently by ignoring
/// orders with existing reservations. Exceptions trigger bus retries; exhausted retries
/// send the message to the "catalog-order-placed_error" queue.
/// </summary>
public sealed class OrderPlacedConsumer(CatalogDbContext db, ProductCache cache, ILogger<OrderPlacedConsumer> logger)
    : IConsumer<OrderPlaced>
{
    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        if (await db.StockReservations.AnyAsync(r => r.OrderId == message.OrderId, ct))
        {
            logger.LogInformation("Order {OrderId} was already processed; ignoring duplicate delivery", message.OrderId);
            return;
        }

        var productIds = message.Lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        foreach (var line in message.Lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                logger.LogWarning("Order {OrderId} references unknown product {ProductId}", message.OrderId, line.ProductId);
                continue;
            }

            var reserved = Math.Min(line.Quantity, product.StockQuantity);
            if (reserved < line.Quantity)
            {
                // Another order won the race. A real system would compensate (cancel / backorder) via a saga.
                logger.LogWarning(
                    "Only {Reserved} of {Requested} units of {ProductId} were available for order {OrderId}",
                    reserved, line.Quantity, line.ProductId, message.OrderId);
            }

            product.StockQuantity -= reserved;
            db.StockReservations.Add(new StockReservation
            {
                OrderId = message.OrderId,
                ProductId = line.ProductId,
                Quantity = reserved,
            });
        }

        await db.SaveChangesAsync(ct);

        foreach (var id in productIds)
        {
            await cache.RemoveAsync(id, ct);
        }

        logger.LogInformation("Reserved stock for order {OrderId} ({Lines} lines)", message.OrderId, message.Lines.Count);
    }
}
