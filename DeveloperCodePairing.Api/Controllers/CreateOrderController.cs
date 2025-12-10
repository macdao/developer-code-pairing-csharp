using DeveloperCodePairing.Api.Adapter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperCodePairing.Api.Controllers
{
    /// <summary>
    /// REST controller for order creation.
    /// </summary>
    [ApiController]
    [Route("api/v1")]
    [Authorize]
    [Produces("application/json")]
    public class CreateOrderController(
        CreateOrderAdapter createOrderAdapter,
        ILogger<CreateOrderController> logger)
        : ControllerBase
    {
        private readonly CreateOrderAdapter _createOrderAdapter = createOrderAdapter ?? throw new ArgumentNullException(nameof(createOrderAdapter));
        private readonly ILogger<CreateOrderController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Creates a new order
        /// </summary>
        /// <param name="request">The order creation request</param>
        /// <returns>The created order information</returns>
        [HttpPost("orders")]
        [ProducesResponseType(typeof(CreateOrderAdapter.CreateOrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CreateOrderAdapter.CreateOrderResponse>> CreateOrder([FromBody] CreateOrderAdapter.CreateOrderRequest request)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedAccessException("User not authenticated");

            _logger.LogInformation("Creating order for user {UserId}", userId);

            var response = await _createOrderAdapter.CreateOrder(request, userId);

            _logger.LogInformation("Order created successfully with ID {OrderId}", response.Data.OrderId);

            return Created(
                $"/api/v1/orders/{response.Data.OrderId}",
                response);
        }
    }
}