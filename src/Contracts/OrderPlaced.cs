namespace MicroShop.Contracts;

/// <summary>
/// Published when an order is placed.
/// Used by Catalog to reserve stock and Notifications to send a confirmation email.
/// Keep the namespace and type name unchanged, as MassTransit uses them to generate
/// the RabbitMQ exchange name.
/// </summary>
public sealed record OrderPlaced(
    Guid OrderId,
    string CustomerEmail,
    decimal Total,
    DateTime PlacedAtUtc,
    IReadOnlyList<OrderPlacedLine> Lines);

public sealed record OrderPlacedLine(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

