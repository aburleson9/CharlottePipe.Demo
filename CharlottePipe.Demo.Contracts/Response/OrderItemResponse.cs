namespace CharlottePipe.Demo.Contracts;

public sealed class OrderItemResponse
{
    /// <summary>
    /// Gets the identifier of the ordered product.
    /// </summary>
    public int ProductId { get; init; }

    /// <summary>
    /// Gets the name of the ordered product.
    /// </summary>
    public required string ProductName { get; init; }

    /// <summary>
    /// Gets the quantity ordered.
    /// </summary>
    public int Quantity { get; init; }

    /// <summary>
    /// Gets the unit price recorded for the ordered product.
    /// </summary>
    public decimal UnitPrice { get; init; }
}
