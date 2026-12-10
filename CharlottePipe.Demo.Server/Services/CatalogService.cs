using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace CharlottePipe.Demo.Server.Services;

public sealed class CatalogService(AppDbContext db) : ICatalogService
{
    private readonly AppDbContext _db = db;

    /// <summary>
    /// <see cref="ICatalogService.GetProductsAsync(CancellationToken)"/>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns></returns>
    public async Task<IReadOnlyList<ProductResponse>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .OrderBy(product => product.Name)
            .Select(product => new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                UnitPrice = product.UnitPrice
            })
            .ToListAsync(cancellationToken);
    }


    /// <summary>
    /// <see cref="ICatalogService.GetLocationsAsync(CancellationToken)"/>
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns></returns>
    public async Task<IReadOnlyList<LocationResponse>> GetLocationsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Locations
            .AsNoTracking()
            .OrderBy(location => location.Name)
            .Select(location => new LocationResponse
            {
                Id = location.Id,
                Name = location.Name,
                City = location.City,
                State = location.State
            })
            .ToListAsync(cancellationToken);
    }
}
