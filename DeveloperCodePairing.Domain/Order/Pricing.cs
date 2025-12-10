namespace DeveloperCodePairing.Domain.Order
{
    public record Pricing(decimal ItemsTotal, decimal PackagingFee, decimal DeliveryFee, decimal FinalAmount)
    {
        public const decimal PACKAGING_FEE = 1.00m;
        public const decimal DELIVERY_FEE = 3.00m;

        public static Pricing Calculate(List<OrderItem> items)
        {
            var itemsTotal = items.Select(item => item.Subtotal).FirstOrDefault();
            var finalAmount = itemsTotal + PACKAGING_FEE + DELIVERY_FEE;

            return new Pricing(itemsTotal, PACKAGING_FEE, DELIVERY_FEE, finalAmount);
        }
    }
}