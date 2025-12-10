using DeveloperCodePairing.Application.Service;

namespace DeveloperCodePairing.Api.Adapter
{
    /// <summary>
    /// Adapter for order retrieval operations.
    /// Acts as a bridge between the web layer and application layer.
    /// </summary>
    public class GetOrderAdapter(
        GetOrderService getOrderService,
        ILogger<GetOrderAdapter> logger)
    {
        private readonly GetOrderService _getOrderService = getOrderService ?? throw new ArgumentNullException(nameof(getOrderService));
        private readonly ILogger<GetOrderAdapter> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Retrieves an order by ID
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="userId">The user ID from authentication</param>
        /// <returns>The order details</returns>
        public async Task<GetOrderResponse> GetOrder(string orderId, string userId)
        {
            _logger.LogInformation("Retrieving order {OrderId} for user {UserId}", orderId, userId);

            var query = new GetOrderService.GetOrderQuery(orderId, userId);
            var result = await _getOrderService.GetOrder(query);

            _logger.LogInformation("Order {OrderId} retrieved successfully", orderId);

            return ToResponse(result);
        }

        /// <summary>
        /// Converts application result to web response
        /// </summary>
        private static GetOrderResponse ToResponse(GetOrderService.GetOrderResult result)
        {
            return new GetOrderResponse(
                0,
                "订单获取成功",
                new GetOrderData(
                    result.OrderId,
                    result.OrderNumber,
                    result.UserId,
                    result.MerchantId,
                    result.Items.Select(item => new OrderItemData(
                        item.DishId,
                        item.DishName,
                        item.Quantity,
                        item.Price)).ToList(),
                    new DeliveryInfoData(
                        result.DeliveryInfo.RecipientName,
                        result.DeliveryInfo.RecipientPhone,
                        result.DeliveryInfo.Address),
                    result.Remark,
                    result.Status,
                    new GetPricingData(
                        result.Pricing.ItemsTotal,
                        result.Pricing.PackagingFee,
                        result.Pricing.DeliveryFee,
                        result.Pricing.FinalAmount),
                    result.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")));
        }

        /// <summary>
        /// Response DTO for getting an order
        /// </summary>
        public record GetOrderResponse(
            int Code,
            string Message,
            GetOrderData Data);

        /// <summary>
        /// Order data in response
        /// </summary>
        public record GetOrderData(
            string OrderId,
            string OrderNumber,
            string UserId,
            string MerchantId,
            List<OrderItemData> Items,
            DeliveryInfoData DeliveryInfo,
            string? Remark,
            string Status,
            GetPricingData Pricing,
            string CreatedAt);

        /// <summary>
        /// Order item data in response
        /// </summary>
        public record OrderItemData(
            string DishId,
            string DishName,
            int Quantity,
            decimal Price);

        /// <summary>
        /// Delivery information data in response
        /// </summary>
        public record DeliveryInfoData(
            string RecipientName,
            string RecipientPhone,
            string Address);

        /// <summary>
        /// Pricing information
        /// </summary>
        public record GetPricingData(
            decimal ItemsTotal,
            decimal PackagingFee,
            decimal DeliveryFee,
            decimal FinalAmount);
    }
}