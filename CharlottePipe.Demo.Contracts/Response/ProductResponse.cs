namespace CharlottePipe.Demo.Contracts;

public sealed class ProductResponse
{
    /// <summary>
    /// Gets the unique identifier of the product.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the product name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the product category.
    /// </summary>
    public required string Category { get; init; }

    /// <summary>
    /// Gets the unit price of the product.
    /// </summary>
    public decimal UnitPrice { get; init; }
}
