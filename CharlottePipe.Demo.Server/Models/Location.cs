namespace CharlottePipe.Demo.Server.Models;

public sealed class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = [];
}
