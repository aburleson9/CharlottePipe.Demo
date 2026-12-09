namespace CharlottePipe.Demo.Server.Models;

public sealed class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderedAtUtc { get; set; }
    public string Status { get; set; } = "Submitted";

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
}
