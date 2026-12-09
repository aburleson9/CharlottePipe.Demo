using System.Net.Http.Json;
using CharlottePipe.Demo.Contracts;

namespace CharlottePipe.Demo.Client.Services;

public sealed class OrdersApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ProductDto>>("api/products", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<LocationDto>>("api/locations", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<OrderDto>>("api/orders", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<DailyProductCostDto>> GetDailyProductCostsAsync(
        int days = 30,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<DailyProductCostDto>>(
            $"api/orders/cost-by-product-type?days={days}", cancellationToken) ?? [];
    }

    public async Task CreateOrderAsync(CreateOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/orders", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
