using CharlottePipe.Demo.Contracts;

namespace CharlottePipe.Demo.Server.Services;

public interface ICostService
{
    /// <summary>
    /// Gets daily costs grouped by product type.
    /// </summary>
    /// <param name="days">The number of days to include in the results.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A list of daily product costs.</returns>
    Task<IReadOnlyList<DailyProductCostResponse>> GetDailyProductCostsAsync(int? days,
                                                                            CancellationToken cancellationToken = default);
}
