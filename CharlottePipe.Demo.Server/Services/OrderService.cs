using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Data;
using CharlottePipe.Demo.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace CharlottePipe.Demo.Server.Services;

public sealed class OrderService(AppDbContext db) : IOrderService
{
    private readonly AppDbContext _db = db;

    /// <summary>
    /// <see cref="IOrderService.GetOrdersAsync(CancellationToken)"/>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A list of orders.</returns>
    public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Include(order => order.Location)
            .Include(order => order.Items)
                .ThenInclude(item => item.Product)
            .OrderByDescending(order => order.OrderedAtUtc)
            .Select(order => new OrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderedAtUtc = order.OrderedAtUtc,
                Status = order.Status,
                LocationName = order.Location.Name,
                Total = order.Items.Sum(item => item.Quantity * item.UnitPrice),
                Items = order.Items.Select(item => new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// <see cref="IOrderService.CreateOrderAsync(CreateOrderRequest, CancellationToken)"/>
    /// </summary>
    /// <param name="request">The order to create.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The created order response.</returns>
    public async Task<CreateOrderResponse> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.LocationId <= 0 || request.Items is null || request.Items.Count == 0)
        {
            throw new OrderValidationException("An order must include a location and at least one product.");
        }

        if (request.Items.Any(item => item.Quantity <= 0))
        {
            throw new OrderValidationException("Order quantities must be greater than zero.");
        }

        var locationExists = await _db.Locations
            .AnyAsync(location => location.Id == request.LocationId, cancellationToken);
        if (!locationExists)
        {
            throw new OrderValidationException("The selected location does not exist.");
        }

        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToArray();
        var products = await _db.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        if (products.Count != productIds.Length)
        {
            throw new OrderValidationException("One or more selected products do not exist or are inactive.");
        }

        var order = new Order
        {
            OrderNumber = $"CP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            OrderedAtUtc = DateTime.UtcNow,
            LocationId = request.LocationId,
            Items = request.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = products[item.ProductId].UnitPrice
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateOrderResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber
        };
    }
}
