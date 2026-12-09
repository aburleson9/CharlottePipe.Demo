namespace CharlottePipe.Demo.Contracts;

public sealed record ProductDto(
    int Id,
    string Name,
    string Category,
    decimal UnitPrice);

public sealed record LocationDto(
    int Id,
    string Name,
    string City,
    string State);

public sealed record CreateOrderRequestDto(
    int LocationId,
    List<CreateOrderItemDto>? Items);

public sealed record CreateOrderItemDto(
    int ProductId,
    int Quantity);

public sealed record OrderItemDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public sealed record OrderDto(
    int Id,
    string OrderNumber,
    DateTime OrderedAtUtc,
    string Status,
    string LocationName,
    decimal Total,
    List<OrderItemDto> Items);

public sealed record DailyProductCostDto(
    DateOnly Date,
    string ProductCategory,
    decimal Cost);
