namespace CharlottePipe.Demo.Server.Models;

public sealed class Order
{
    /// <summary>
    /// Gets or sets the unique identifier of the order.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the human-readable order number.
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC timestamp when the order was placed.
    /// </summary>
    public DateTime OrderedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the current status of the order.
    /// </summary>
    public string Status { get; set; } = "Submitted";

    /// <summary>
    /// Gets or sets the identifier of the location receiving the order.
    /// </summary>
    public int LocationId { get; set; }

    /// <summary>
    /// Gets or sets the location receiving the order.
    /// </summary>
    public Location Location { get; set; } = null!;

    /// <summary>
    /// Gets or sets the items included in the order.
    /// </summary>
    public ICollection<OrderItem> Items { get; set; } = [];
}
