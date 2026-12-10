using CharlottePipe.Demo.Contracts;

namespace CharlottePipe.Demo.Server.Services;

public interface ICatalogService
{
    /// <summary>
    /// Get All Products
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<ProductResponse>> GetProductsAsync(CancellationToken cancellationToken = default);

   /// <summary>
   /// Gets all Locations
   /// </summary>
   /// <param name="cancellationToken"></param>
    Task<IReadOnlyList<LocationResponse>> GetLocationsAsync(CancellationToken cancellationToken = default);
}
