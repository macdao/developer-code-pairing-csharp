using DeveloperCodePairing.Domain.Dish;
using DeveloperCodePairing.Domain.Order;

namespace DeveloperCodePairing.Tests.Unit.Domain.Order;

[TestClass]
public class PricingTests
{
    [TestMethod]
    public void Calculate_ShouldReturnCorrectPricing_WithSingleItem()
    {
        // Arrange
        var dishId = new DishId("dish-001");
        var orderItem = new OrderItem(dishId, "宫保鸡丁", 2, 25.00m);
        var items = new List<OrderItem> { orderItem };

        // Act
        var pricing = Pricing.Calculate(items);

        // Assert
        pricing.ItemsTotal.Should().Be(50.00m); // 2 * 25.00
        pricing.PackagingFee.Should().Be(1.00m);
        pricing.DeliveryFee.Should().Be(3.00m);
        pricing.FinalAmount.Should().Be(54.00m); // 50.00 + 1.00 + 3.00
    }

    [TestMethod]
    public void Calculate_ShouldReturnCorrectPricing_WithEmptyItems()
    {
        // Arrange
        var items = new List<OrderItem>();

        // Act
        var pricing = Pricing.Calculate(items);

        // Assert
        pricing.ItemsTotal.Should().Be(0.00m);
        pricing.PackagingFee.Should().Be(1.00m);
        pricing.DeliveryFee.Should().Be(3.00m);
        pricing.FinalAmount.Should().Be(4.00m); // 0.00 + 1.00 + 3.00
    }
}