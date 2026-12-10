namespace CharlottePipe.Demo.Server.Models;

public sealed class OrderItem
{
    /// <summary>
    /// Gets or sets the unique identifier of the order item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the product ordered.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the unit price recorded for the product at the time of ordering.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the containing order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the containing order.
    /// </summary>
    public Order Order { get; set; } = null!;

    /// <summary>
    /// Gets or sets the identifier of the ordered product.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the ordered product.
    /// </summary>
    public Product Product { get; set; } = null!;
}
