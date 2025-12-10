using DeveloperCodePairing.Application.Exceptions;
using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Domain.Order;
using System.ComponentModel.DataAnnotations;

namespace DeveloperCodePairing.Application.Service
{
    /// <summary>
    /// Application service for querying order details.
    /// </summary>
    public class GetOrderService
    {
        private readonly ILoadOrderPort _loadOrderPort;

        /// <summary>
        /// Initializes a new instance of the GetOrderService class.
        /// </summary>
        /// <param name="loadOrderPort">The port for loading orders</param>
        public GetOrderService(ILoadOrderPort loadOrderPort)
        {
            _loadOrderPort = loadOrderPort ?? throw new ArgumentNullException(nameof(loadOrderPort));
        }

        /// <summary>
        /// Query for getting an order
        /// </summary>
        public record GetOrderQuery([Required] string OrderId, [Required] string UserId);

        /// <summary>
        /// Result for order query
        /// </summary>
        public record GetOrderResult(
            string OrderId,
            string OrderNumber,
            string UserId,
            string MerchantId,
            List<GetOrderResult.OrderItemDto> Items,
            GetOrderResult.DeliveryInfoDto DeliveryInfo,
            string? Remark,
            string Status,
            GetOrderResult.PricingDto Pricing,
            DateTime CreatedAt)
        {
            /// <summary>
            /// DTO for order items
            /// </summary>
            public record OrderItemDto(string DishId, string DishName, int Quantity, decimal Price);

            /// <summary>
            /// DTO for delivery information
            /// </summary>
            public record DeliveryInfoDto(string RecipientName, string RecipientPhone, string Address);

            /// <summary>
            /// DTO for pricing information
            /// </summary>
            public record PricingDto(
                decimal ItemsTotal,
                decimal PackagingFee,
                decimal DeliveryFee,
                decimal FinalAmount);
        }

        /// <summary>
        /// Retrieves an order by ID
        /// </summary>
        /// <param name="query">The order query</param>
        /// <returns>The order result</returns>
        /// <exception cref="OrderNotFoundException">Thrown when order is not found or doesn't belong to user</exception>
        public async Task<GetOrderResult> GetOrder(GetOrderQuery query)
        {
            // Query order by orderId
            var order = await _loadOrderPort.FindById(new OrderId(query.OrderId))
                ?? throw new OrderNotFoundException($"订单不存在: {query.OrderId}");

            // Verify order ownership
            if (order.UserId.Value != query.UserId)
            {
                throw new OrderNotFoundException($"订单不存在: {query.OrderId}");
            }

            // Convert Order domain object to GetOrderResult
            return ConvertToResult(order);
        }

        /// <summary>
        /// Converts Order domain object to GetOrderResult
        /// </summary>
        /// <param name="order">The order domain object</param>
        /// <returns>The order result</returns>
        private GetOrderResult ConvertToResult(Order order)
        {
            var itemDtos = order.Items.Select(item =>
                new GetOrderResult.OrderItemDto(
                    item.DishId.Value,
                    item.DishName,
                    item.Quantity,
                    item.Price)).ToList();

            var deliveryInfoDto = new GetOrderResult.DeliveryInfoDto(
                order.DeliveryInfo.RecipientName,
                order.DeliveryInfo.RecipientPhone,
                order.DeliveryInfo.Address);

            var pricingDto = new GetOrderResult.PricingDto(
                order.Pricing.ItemsTotal,
                order.Pricing.PackagingFee,
                order.Pricing.DeliveryFee,
                order.Pricing.FinalAmount);

            return new GetOrderResult(
                order.Id.Value,
                order.OrderNumber.Value,
                order.UserId.Value,
                order.MerchantId.Value,
                itemDtos,
                deliveryInfoDto,
                order.Remark,
                order.Status.ToString(),
                pricingDto,
                order.CreatedAt);
        }
    }
}