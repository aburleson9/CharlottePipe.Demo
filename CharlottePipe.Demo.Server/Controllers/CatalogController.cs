using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace CharlottePipe.Demo.Server.Controllers;

[ApiController]
[Route("api")]
public sealed class CatalogController(ICatalogService catalogService) : ControllerBase
{
    private readonly ICatalogService _catalogService = catalogService;

    /// <summary>
    /// Gets List of available Products
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns> A <see cref="Task{IReadOnlyList{ProductResponse}}"/> representing the asynchronous operation.</returns>
    /// <response code="200">Returns a list of available products.</response>
    [HttpGet("products")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetProductsAsync(CancellationToken cancellationToken)
    {
        return Ok(await _catalogService.GetProductsAsync(cancellationToken));
    }

    /// <summary>
    /// Gets List of availble Locations
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns> A <see cref="Task{IReadOnlyList{LocationResponse}}"/> representing the asynchronous operation.</returns>
    /// <response code="200">Returns a list of available locations.</response>
    [HttpGet("locations")]
    [ProducesResponseType(typeof(IReadOnlyList<LocationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LocationResponse>>> GetLocationsAsync(CancellationToken cancellationToken)
    {
        return Ok(await _catalogService.GetLocationsAsync(cancellationToken));
    }
}
