using DeveloperCodePairing.Domain.Merchant;
using DeveloperCodePairing.Domain.User;

namespace DeveloperCodePairing.Domain.Order
{
    public class Order
    {
        public OrderId Id { get; }
        public OrderNumber OrderNumber { get; }
        public UserId UserId { get; }
        public MerchantId MerchantId { get; }
        public IReadOnlyList<OrderItem> Items { get; }
        public DeliveryInfo DeliveryInfo { get; }
        public string Remark { get; }
        public OrderStatus Status { get; private set; }
        public Pricing Pricing { get; }
        public DateTime CreatedAt { get; }
        public DateTime UpdatedAt { get; private set; }

        public Order(
            UserId userId,
            MerchantId merchantId,
            List<OrderItem> items,
            DeliveryInfo deliveryInfo,
            string remark)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("订单必须至少包含一个餐品", nameof(items));
            }

            if (!string.IsNullOrWhiteSpace(remark) && remark.Length > 200)
            {
                throw new ArgumentException("备注长度不能超过200字符", nameof(remark));
            }

            Id = new OrderId(Identities.GenerateId());
            OrderNumber = new OrderNumber();
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            MerchantId = merchantId ?? throw new ArgumentNullException(nameof(merchantId));
            Items = items.AsReadOnly();
            DeliveryInfo = deliveryInfo ?? throw new ArgumentNullException(nameof(deliveryInfo));
            Remark = remark;
            Status = OrderStatus.PendingPayment;
            Pricing = Pricing.Calculate(items);
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public Order(
            OrderId id,
            OrderNumber orderNumber,
            UserId userId,
            MerchantId merchantId,
            List<OrderItem> items,
            DeliveryInfo deliveryInfo,
            string remark,
            OrderStatus status,
            Pricing pricing,
            DateTime createdAt,
            DateTime updatedAt)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            OrderNumber = orderNumber ?? throw new ArgumentNullException(nameof(orderNumber));
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            MerchantId = merchantId ?? throw new ArgumentNullException(nameof(merchantId));
            Items = items?.AsReadOnly() ?? throw new ArgumentNullException(nameof(items));
            DeliveryInfo = deliveryInfo ?? throw new ArgumentNullException(nameof(deliveryInfo));
            Remark = remark;
            Status = status;
            Pricing = pricing ?? throw new ArgumentNullException(nameof(pricing));
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}