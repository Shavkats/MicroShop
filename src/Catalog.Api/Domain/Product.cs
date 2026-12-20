namespace MicroShop.Catalog.Api.Domain;

public class Product
{
    // Time-ordered version 7 GUIDs are used to keep the primary-key index compact in PostgreSQL.
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Optimistic concurrency token mapped to PostgreSQL xmin.</summary>
    public uint Version { get; set; }
}

/// <summary>
/// Tracks stock reservations and prevents duplicate order processing.
/// </summary>
public class StockReservation
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAtUtc { get; set; } = DateTime.UtcNow;
}

