namespace CharlottePipe.Demo.Contracts;

public sealed class LocationResponse
{
    /// <summary>
    /// Gets the unique identifier of the location.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the location name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the city where the location is based.
    /// </summary>
    public required string City { get; init; }

    /// <summary>
    /// Gets the state where the location is based.
    /// </summary>
    public required string State { get; init; }
}
