namespace CharlottePipe.Demo.Contracts;

public sealed class OrderResponse
{
    /// <summary>
    /// Gets the unique identifier of the order.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the human-readable order number.
    /// </summary>
    public required string OrderNumber { get; init; }

    /// <summary>
    /// Gets the UTC timestamp when the order was placed.
    /// </summary>
    public DateTime OrderedAtUtc { get; init; }

    /// <summary>
    /// Gets the current order status.
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Gets the name of the order's destination location.
    /// </summary>
    public required string LocationName { get; init; }

    /// <summary>
    /// Gets the total cost of the order.
    /// </summary>
    public decimal Total { get; init; }

    /// <summary>
    /// Gets the items included in the order.
    /// </summary>
    public required List<OrderItemResponse> Items { get; init; }
}
