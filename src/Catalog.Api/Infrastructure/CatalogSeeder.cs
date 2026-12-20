using MicroShop.Catalog.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MicroShop.Catalog.Api.Infrastructure;

public static class CatalogSeeder
{
    // Fixed ids so the README / requests.http examples can reference them.
    public static readonly Guid KeyboardId = new("00000000-0000-0000-0000-000000000001");
    public static readonly Guid MouseId = new("00000000-0000-0000-0000-000000000002");
    public static readonly Guid MonitorId = new("00000000-0000-0000-0000-000000000003");

    public static async Task SeedAsync(CatalogDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        db.Products.AddRange(
            new Product { Id = KeyboardId, Name = "Mechanical Keyboard", Description = "Hot-swappable, tactile switches", Price = 89.99m, StockQuantity = 50 },
            new Product { Id = MouseId, Name = "Wireless Mouse", Description = "Ergonomic, 2.4 GHz", Price = 29.50m, StockQuantity = 120 },
            new Product { Id = MonitorId, Name = "27\" 4K Monitor", Description = "IPS panel, USB-C", Price = 329.00m, StockQuantity = 15 });

        await db.SaveChangesAsync(cancellationToken);
    }
}