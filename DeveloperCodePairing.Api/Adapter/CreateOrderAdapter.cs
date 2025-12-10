using DeveloperCodePairing.Application.Service;
using System.ComponentModel.DataAnnotations;

namespace DeveloperCodePairing.Api.Adapter
{
    /// <summary>
    /// Adapter for order creation operations.
    /// Acts as a bridge between the web layer and application layer.
    /// </summary>
    public class CreateOrderAdapter(
        CreateOrderService createOrderService,
        ILogger<CreateOrderAdapter> logger)
    {
        private readonly CreateOrderService _createOrderService = createOrderService ?? throw new ArgumentNullException(nameof(createOrderService));
        private readonly ILogger<CreateOrderAdapter> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Creates a new order
        /// </summary>
        /// <param name="request">The order creation request</param>
        /// <param name="userId">The user ID from authentication</param>
        /// <returns>The created order response</returns>
        public async Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request, string userId)
        {
            _logger.LogInformation("Creating order for user {UserId}", userId);

            var command = ToCommand(request, userId);
            var result = await _createOrderService.CreateOrder(command);

            _logger.LogInformation("Order created successfully with ID {OrderId}", result.OrderId);

            return ToResponse(result);
        }

        /// <summary>
        /// Converts web request to application command
        /// </summary>
        private static CreateOrderService.CreateOrderCommand ToCommand(CreateOrderRequest request, string userId)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("User ID cannot be null or empty", nameof(userId));

            var items = request.Items.Select(item => new CreateOrderService.CreateOrderCommand.OrderItemDto(
                item.DishId,
                item.DishName,
                item.Quantity,
                item.Price)).ToList();

            var deliveryInfo = new CreateOrderService.CreateOrderCommand.DeliveryInfoDto(
                request.DeliveryInfo.RecipientName,
                request.DeliveryInfo.RecipientPhone,
                request.DeliveryInfo.Address);

            return new CreateOrderService.CreateOrderCommand(
                userId,
                request.MerchantId,
                items,
                deliveryInfo,
                request.Remark);
        }

        /// <summary>
        /// Converts application result to web response
        /// </summary>
        private static CreateOrderResponse ToResponse(CreateOrderService.CreateOrderResult result)
        {
            return new CreateOrderResponse(
                0,
                "订单创建成功",
                new OrderData(
                    result.OrderId,
                    result.OrderNumber,
                    result.Status,
                    new PricingData(
                        result.Pricing.ItemsTotal,
                        result.Pricing.PackagingFee,
                        result.Pricing.DeliveryFee,
                        result.Pricing.FinalAmount),
                    result.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")));
        }

        /// <summary>
        /// Request DTO for creating an order
        /// </summary>
        public record CreateOrderRequest(
            [Required(ErrorMessage = "商家ID不能为空")]
            string MerchantId,

            [Required(ErrorMessage = "订单项不能为空")]
            [MinLength(1, ErrorMessage = "订单至少包含一个餐品")]
            List<OrderItemRequest> Items,

            [Required(ErrorMessage = "配送信息不能为空")]
            DeliveryInfoRequest DeliveryInfo,

            [StringLength(200, ErrorMessage = "备注长度不能超过200字符")]
            string? Remark);

        /// <summary>
        /// Order item in request
        /// </summary>
        public record OrderItemRequest(
            [Required(ErrorMessage = "餐品ID不能为空")]
            string DishId,

            [Required(ErrorMessage = "餐品名称不能为空")]
            string DishName,

            [Range(1, int.MaxValue, ErrorMessage = "数量必须大于0")]
            int Quantity,

            [Range(0.01, double.MaxValue, ErrorMessage = "价格必须大于0")]
            decimal Price);

        /// <summary>
        /// Delivery information in request
        /// </summary>
        public record DeliveryInfoRequest(
            [Required(ErrorMessage = "收货人姓名不能为空")]
            string RecipientName,

            [Required(ErrorMessage = "收货人手机号不能为空")]
            [RegularExpression(@"^1[3-9]\d{9}$", ErrorMessage = "手机号格式不正确")]
            string RecipientPhone,

            [Required(ErrorMessage = "收货地址不能为空")]
            [StringLength(500, ErrorMessage = "地址长度不能超过500字符")]
            string Address);

        /// <summary>
        /// Response DTO for creating an order
        /// </summary>
        public record CreateOrderResponse(
            int Code,
            string Message,
            OrderData Data);

        /// <summary>
        /// Order data in response
        /// </summary>
        public record OrderData(
            string OrderId,
            string OrderNumber,
            string Status,
            PricingData Pricing,
            string CreatedAt);

        /// <summary>
        /// Pricing information
        /// </summary>
        public record PricingData(
            decimal ItemsTotal,
            decimal PackagingFee,
            decimal DeliveryFee,
            decimal FinalAmount);
    }
}