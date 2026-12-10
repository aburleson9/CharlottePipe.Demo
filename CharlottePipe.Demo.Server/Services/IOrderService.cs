using CharlottePipe.Demo.Contracts;

namespace CharlottePipe.Demo.Server.Services;

public interface IOrderService
{
    /// <summary>
    /// Gets all orders.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A list of orders.</returns>
    Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="request">The order to create.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The created order response.</returns>
    Task<CreateOrderResponse> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);
}
