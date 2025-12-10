using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Domain.Dish;
using DeveloperCodePairing.Domain.Merchant;
using DeveloperCodePairing.Domain.Order;
using DeveloperCodePairing.Domain.User;
using System.ComponentModel.DataAnnotations;

namespace DeveloperCodePairing.Application.Service
{
    /// <summary>
    /// Application service for creating orders.
    /// </summary>
    public class CreateOrderService
    {
        private readonly ISaveOrderPort _saveOrderPort;

        /// <summary>
        /// Initializes a new instance of the CreateOrderService class.
        /// </summary>
        /// <param name="saveOrderPort">The port for saving orders</param>
        public CreateOrderService(ISaveOrderPort saveOrderPort)
        {
            _saveOrderPort = saveOrderPort ?? throw new ArgumentNullException(nameof(saveOrderPort));
        }

        /// <summary>
        /// Command for creating a new order
        /// </summary>
        public record CreateOrderCommand(
            [Required] string UserId,
            [Required] string MerchantId,
            [Required, MinLength(1)] List<CreateOrderCommand.OrderItemDto> Items,
            [Required] CreateOrderCommand.DeliveryInfoDto DeliveryInfo,
            [StringLength(200)] string? Remark)
        {
            /// <summary>
            /// DTO for order items
            /// </summary>
            public record OrderItemDto(
                [Required] string DishId,
                [Required] string DishName,
                [Range(1, int.MaxValue)] int Quantity,
                [Range(0, double.MaxValue)] decimal Price);

            /// <summary>
            /// DTO for delivery information
            /// </summary>
            public record DeliveryInfoDto(
                [Required] string RecipientName,
                [Required, RegularExpression(@"^1[3-9]\d{9}$")] string RecipientPhone,
                [Required, StringLength(500)] string Address);
        }

        /// <summary>
        /// Result for order creation
        /// </summary>
        public record CreateOrderResult(
            string OrderId,
            string OrderNumber,
            string Status,
            CreateOrderResult.PricingDto Pricing,
            DateTime CreatedAt)
        {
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
        /// Creates a new order
        /// </summary>
        /// <param name="command">The order creation command</param>
        /// <returns>The created order result</returns>
        public async Task<CreateOrderResult> CreateOrder(CreateOrderCommand command)
        {
            var userId = new UserId(command.UserId);
            var merchantId = new MerchantId(command.MerchantId);

            var items = command.Items.Select(dto =>
                new OrderItem(new DishId(dto.DishId), dto.DishName, dto.Quantity, dto.Price)).ToList();

            var deliveryInfo = new DeliveryInfo(
                command.DeliveryInfo.RecipientName,
                command.DeliveryInfo.RecipientPhone,
                command.DeliveryInfo.Address);

            var order = new Order(userId, merchantId, items, deliveryInfo, command.Remark ?? string.Empty);

            await _saveOrderPort.Save(order);

            return new CreateOrderResult(
                order.Id.Value,
                order.OrderNumber.Value,
                order.Status.ToString(),
                new CreateOrderResult.PricingDto(
                    order.Pricing.ItemsTotal,
                    order.Pricing.PackagingFee,
                    order.Pricing.DeliveryFee,
                    order.Pricing.FinalAmount),
                order.CreatedAt);
        }
    }
}