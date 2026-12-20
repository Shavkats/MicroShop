using Mapster;
using MicroShop.Catalog.Api.Domain;

namespace MicroShop.Catalog.Api.Features.Products;

/// <summary>Picked up by TypeAdapterConfig.GlobalSettings.Scan(...) at startup.</summary>
public sealed class ProductMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>()
            .Map(dest => dest.InStock, src => src.StockQuantity > 0);
    }
}