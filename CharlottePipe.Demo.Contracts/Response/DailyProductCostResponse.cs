namespace CharlottePipe.Demo.Contracts;

public sealed class DailyProductCostResponse
{
    /// <summary>
    /// Gets the date represented by the cost entry.
    /// </summary>
    public DateOnly Date { get; init; }

    /// <summary>
    /// Gets the product category represented by the cost entry.
    /// </summary>
    public required string ProductCategory { get; init; }

    /// <summary>
    /// Gets the total cost for the product category on the date.
    /// </summary>
    public decimal Cost { get; init; }
}
