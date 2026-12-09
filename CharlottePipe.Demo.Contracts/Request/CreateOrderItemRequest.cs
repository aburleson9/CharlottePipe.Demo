namespace CharlottePipe.Demo.Contracts;

public sealed class CreateOrderItemRequest
{
    /// <summary>
    /// Gets the identifier of the product being ordered.
    /// </summary>
    public int ProductId { get; init; }

    /// <summary>
    /// Gets the quantity of the product being ordered.
    /// </summary>
    public int Quantity { get; init; }
}
