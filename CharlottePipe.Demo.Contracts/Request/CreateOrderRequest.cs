namespace CharlottePipe.Demo.Contracts;

public sealed class CreateOrderRequest
{
    /// <summary>
    /// Gets the identifier of the location receiving the order.
    /// </summary>
    public int LocationId { get; init; }

    /// <summary>
    /// Gets the products and quantities included in the order.
    /// </summary>
    public List<CreateOrderItemRequest> Items { get; init; } = [];
}
