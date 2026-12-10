using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace CharlottePipe.Demo.Server.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService orderService, 
                                     ICostService costService) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;
    private readonly ICostService _costService = costService;


    /// <summary>
    /// Gets a list of orders.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A <see cref="Task{IReadOnlyList{OrderResponse}}"/> representing the asynchronous operation.</returns>
    /// <response code="200">Returns a list of orders.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrdersAsync(
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrdersAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets daily costs grouped by product type.
    /// </summary>
    /// <param name="days">The number of days to include in the results.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A <see cref="Task{IReadOnlyList{DailyProductCostResponse}}"/> representing the asynchronous operation.</returns>
    /// <response code="200">Returns daily product costs.</response>
    [HttpGet("cost-by-product-type")]
    [ProducesResponseType(typeof(IReadOnlyList<DailyProductCostResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DailyProductCostResponse>>> GetCostByProductTypeAsync(
        [FromQuery] int? days,
        CancellationToken cancellationToken)
    {
        return Ok(await _costService.GetDailyProductCostsAsync(days, cancellationToken));
    }

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="request">The order to create.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A <see cref="Task{IActionResult}"/> representing the asynchronous operation.</returns>
    /// <response code="201">Returns the identifier and order number of the created order.</response>
    /// <response code="400">The order request is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrderAsync(CreateOrderRequest request,
                                                      CancellationToken cancellationToken)
    {
        try
        {
            var response = await _orderService.CreateOrderAsync(request, cancellationToken);
            return Created($"/api/orders/{response.Id}", response);
        }
        catch (OrderValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
