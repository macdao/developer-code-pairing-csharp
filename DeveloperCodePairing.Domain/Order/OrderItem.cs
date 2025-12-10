using DeveloperCodePairing.Domain.Dish;

namespace DeveloperCodePairing.Domain.Order
{
    public class OrderItem
    {
        public DishId DishId { get; }
        public string DishName { get; }
        public int Quantity { get; }
        public decimal Price { get; }

        public OrderItem(DishId dishId, string dishName, int quantity, decimal price)
        {
            if (dishId == null)
            {
                throw new ArgumentNullException(nameof(dishId), "餐品ID不能为空");
            }

            if (string.IsNullOrWhiteSpace(dishName))
            {
                throw new ArgumentException("餐品名称不能为空", nameof(dishName));
            }

            if (quantity <= 0)
            {
                throw new ArgumentException("数量必须大于0", nameof(quantity));
            }

            if (price < 0)
            {
                throw new ArgumentException("价格必须大于等于0", nameof(price));
            }

            DishId = dishId;
            DishName = dishName;
            Quantity = quantity;
            Price = price;
        }

        public decimal Subtotal => Price * Quantity;

        public override bool Equals(object? obj)
        {
            return obj is OrderItem other &&
                   Equals(DishId, other.DishId) &&
                   DishName == other.DishName &&
                   Quantity == other.Quantity &&
                   Price == other.Price;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(DishId, DishName, Quantity, Price);
        }
    }
}