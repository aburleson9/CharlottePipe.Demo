using CharlottePipe.Demo.Contracts;
using Xunit;

namespace CharlottePipe.Demo.Tests;

public sealed class OrderResponsesTests
{
    [Fact]
    public void CreateOrderRequest_can_contain_multiple_items()
    {
        var request = new CreateOrderRequest
        {
            LocationId = 7,
            Items =
            [
                new CreateOrderItemRequest { ProductId = 1, Quantity = 12 },
                new CreateOrderItemRequest { ProductId = 2, Quantity = 4 },
                new CreateOrderItemRequest { ProductId = 3, Quantity = 8 }
            ]
        };

        Assert.Equal(7, request.LocationId);
        Assert.NotNull(request.Items);
        Assert.Equal(3, request.Items.Count);
        Assert.Equal(1, request.Items[0].ProductId);
        Assert.Equal(12, request.Items[0].Quantity);
        Assert.Equal(2, request.Items[1].ProductId);
        Assert.Equal(4, request.Items[1].Quantity);
    }

    [Fact]
    public void ProductResponse_preserves_product_details()
    {
        var product = new ProductResponse
        {
            Id = 1,
            Name = "PVC Pipe & Fittings",
            Category = "PVC",
            UnitPrice = 24.50m
        };

        Assert.Equal(1, product.Id);
        Assert.Equal("PVC Pipe & Fittings", product.Name);
        Assert.Equal("PVC", product.Category);
        Assert.Equal(24.50m, product.UnitPrice);
    }

    [Fact]
    public void LocationResponse_preserves_location_details()
    {
        var location = new LocationResponse
        {
            Id = 3,
            Name = "Charlotte Distribution Center",
            City = "Charlotte",
            State = "NC"
        };

        Assert.Equal(3, location.Id);
        Assert.Equal("Charlotte Distribution Center", location.Name);
        Assert.Equal("Charlotte", location.City);
        Assert.Equal("NC", location.State);
    }
}
