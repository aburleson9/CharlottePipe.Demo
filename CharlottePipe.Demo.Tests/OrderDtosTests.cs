using CharlottePipe.Demo.Contracts;
using Xunit;

namespace CharlottePipe.Demo.Tests;

public sealed class OrderDtosTests
{
    [Fact]
    public void CreateOrderRequest_can_contain_multiple_items()
    {
        var request = new CreateOrderRequestDto(
            7,
            [
                new CreateOrderItemDto(1, 12),
                new CreateOrderItemDto(2, 4),
                new CreateOrderItemDto(3, 8)
            ]);

        Assert.Equal(7, request.LocationId);
        Assert.NotNull(request.Items);
        Assert.Equal(3, request.Items.Count);
        Assert.Equal(1, request.Items[0].ProductId);
        Assert.Equal(12, request.Items[0].Quantity);
        Assert.Equal(2, request.Items[1].ProductId);
        Assert.Equal(4, request.Items[1].Quantity);
    }

    [Fact]
    public void ProductDto_preserves_product_details()
    {
        var product = new ProductDto(1, "PVC Pipe & Fittings", "PVC", 24.50m);

        Assert.Equal(1, product.Id);
        Assert.Equal("PVC Pipe & Fittings", product.Name);
        Assert.Equal("PVC", product.Category);
        Assert.Equal(24.50m, product.UnitPrice);
    }

    [Fact]
    public void LocationDto_preserves_location_details()
    {
        var location = new LocationDto(3, "Charlotte Distribution Center", "Charlotte", "NC");

        Assert.Equal(3, location.Id);
        Assert.Equal("Charlotte Distribution Center", location.Name);
        Assert.Equal("Charlotte", location.City);
        Assert.Equal("NC", location.State);
    }
}
