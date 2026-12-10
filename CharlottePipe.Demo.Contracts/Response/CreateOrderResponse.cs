namespace CharlottePipe.Demo.Contracts;

public sealed class CreateOrderResponse
{
    /// <summary>
    /// Gets the identifier of the created order.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the order number assigned to the created order.
    /// </summary>
    public required string OrderNumber { get; init; }
}
