using DeveloperCodePairing.Api.Adapter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperCodePairing.Api.Controllers
{
    /// <summary>
    /// REST controller for order retrieval.
    /// </summary>
    [ApiController]
    [Route("api/v1")]
    [Authorize]
    [Produces("application/json")]
    public class GetOrderController(
        GetOrderAdapter getOrderAdapter,
        ILogger<GetOrderController> logger)
        : ControllerBase
    {
        private readonly GetOrderAdapter _getOrderAdapter = getOrderAdapter ?? throw new ArgumentNullException(nameof(getOrderAdapter));
        private readonly ILogger<GetOrderController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Retrieves an order by ID
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <returns>The order details</returns>
        [HttpGet("orders/{orderId}")]
        [ProducesResponseType(typeof(GetOrderAdapter.GetOrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GetOrderAdapter.GetOrderResponse>> GetOrder(string orderId)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedAccessException("User not authenticated");

            _logger.LogInformation("Retrieving order {OrderId} for user {UserId}", orderId, userId);

            var response = await _getOrderAdapter.GetOrder(orderId, userId);

            _logger.LogInformation("Order {OrderId} retrieved successfully", orderId);

            return Ok(response);
        }
    }
}