using System.Net.Http.Json;
using CharlottePipe.Demo.Contracts;

namespace CharlottePipe.Demo.Client.Services;

public sealed class OrdersApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ProductResponse>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ProductResponse>>("api/products", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<LocationResponse>> GetLocationsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<LocationResponse>>("api/locations", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<OrderResponse>>("api/orders", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<DailyProductCostResponse>> GetDailyProductCostsAsync(
        int days = 30,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<DailyProductCostResponse>>(
            $"api/orders/cost-by-product-type?days={days}", cancellationToken) ?? [];
    }

    public async Task CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
