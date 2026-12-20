using Carter;
using MediatR;

namespace MicroShop.Catalog.Api.Features.Products;

/// <summary>
/// Carter module = the HTTP surface. It only translates HTTP to MediatR requests and back;
/// validation, caching and persistence live in the handlers.
/// </summary>
public sealed class ProductsModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products").WithTags("Products");

        group.MapGet("/", async (int? page, int? pageSize, string? search, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListProductsQuery(page ?? 1, pageSize ?? 20, search), ct)));

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
            await sender.Send(new GetProductByIdQuery(id), ct) is { } product
                ? Results.Ok(product)
                : Results.NotFound());

        group.MapPost("/", async (CreateProductCommand command, ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(command, ct);
            return Results.Created($"/products/{product.Id}", product);
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequest body, ISender sender, CancellationToken ct) =>
            await sender.Send(new UpdateProductCommand(id, body.Name, body.Description, body.Price, body.StockQuantity), ct)
                ? Results.NoContent()
                : Results.NotFound());

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
            await sender.Send(new DeleteProductCommand(id), ct)
                ? Results.NoContent()
                : Results.NotFound());
    }
}
