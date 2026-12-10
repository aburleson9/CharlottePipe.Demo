using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace CharlottePipe.Demo.Server.Services;

public sealed class CostService(AppDbContext db) : ICostService
{
    private readonly AppDbContext _db = db;

    /// <summary>
    /// <see cref="ICostService.GetDailyProductCostsAsync(int?, CancellationToken)"/>
    /// </summary>
    /// <param name="days">The number of days to include in the results.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A list of daily product costs.</returns>
    public async Task<IReadOnlyList<DailyProductCostResponse>> GetDailyProductCostsAsync(int? days,
                                                                                         CancellationToken cancellationToken = default)
    {
        var numberOfDays = Math.Clamp(days ?? 30, 1, 365);
        var startDate = DateTime.UtcNow.Date.AddDays(-numberOfDays + 1);

        var items = await _db.OrderItems
            .AsNoTracking()
            .Where(item => item.Order.OrderedAtUtc >= startDate)
            .Select(item => new
            {
                item.Order.OrderedAtUtc,
                ProductCategory = item.Product.Category,
                Cost = item.Quantity * item.UnitPrice
            })
            .ToListAsync(cancellationToken);

        var result = items
            .GroupBy(item => new
            {
                Date = DateOnly.FromDateTime(item.OrderedAtUtc),
                item.ProductCategory
            })
            .OrderBy(group => group.Key.Date)
            .ThenBy(group => group.Key.ProductCategory)
            .Select(group => new DailyProductCostResponse
            {
                Date = group.Key.Date,
                ProductCategory = group.Key.ProductCategory,
                Cost = group.Sum(item => item.Cost)
            })
            .ToList();

        return result;
    }
}
