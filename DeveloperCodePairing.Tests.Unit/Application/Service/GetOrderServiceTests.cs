using DeveloperCodePairing.Application.Exceptions;
using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Application.Service;
using DeveloperCodePairing.Domain.Order;
using DeveloperCodePairing.Domain.User;
using DeveloperCodePairing.Domain.Dish;
using DeveloperCodePairing.Domain.Merchant;
using Moq;

namespace DeveloperCodePairing.Tests.Unit.Application.Service;

[TestClass]
public class GetOrderServiceTests
{
    private Mock<ILoadOrderPort> _mockLoadOrderPort = null!;
    private GetOrderService _getOrderService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockLoadOrderPort = new Mock<ILoadOrderPort>();
        _getOrderService = new GetOrderService(_mockLoadOrderPort.Object);
    }

    [TestMethod]
    public async Task GetOrder_ShouldReturnOrder_WhenOrderExists()
    {
        // Arrange
        var userId = "user-001";
        var order = CreateTestOrder(userId);

        _mockLoadOrderPort
            .Setup(x => x.FindById(It.IsAny<OrderId>()))
            .ReturnsAsync(order);

        var query = new GetOrderService.GetOrderQuery(order.Id.Value, userId);

        // Act
        var result = await _getOrderService.GetOrder(query);

        // Assert
        result.Should().NotBeNull();
        result.OrderId.Should().Be(order.Id.Value);
        result.OrderNumber.Should().Be(order.OrderNumber.Value);
        result.UserId.Should().Be(userId);
        result.MerchantId.Should().Be("merchant-001");
        result.Items.Should().HaveCount(1);
        result.Items[0].DishId.Should().Be("dish-001");
        result.Items[0].DishName.Should().Be("宫保鸡丁");
        result.Items[0].Quantity.Should().Be(2);
        result.Items[0].Price.Should().Be(25.00m);
        result.DeliveryInfo.RecipientName.Should().Be("张三");
        result.DeliveryInfo.RecipientPhone.Should().Be("13800138000");
        result.DeliveryInfo.Address.Should().Be("北京市朝阳区某某街道123号");
        result.Remark.Should().Be("少辣");
        result.Status.Should().Be("PendingPayment");
        result.Pricing.ItemsTotal.Should().Be(50.00m);
        result.Pricing.PackagingFee.Should().Be(1.00m);
        result.Pricing.DeliveryFee.Should().Be(3.00m);
        result.Pricing.FinalAmount.Should().Be(54.00m);
    }

    [TestMethod]
    public async Task GetOrder_ShouldThrowOrderNotFoundException_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = "non-existent-order";
        var userId = "user-001";

        _mockLoadOrderPort
            .Setup(x => x.FindById(It.IsAny<OrderId>()))
            .ReturnsAsync((Order?)null);

        var query = new GetOrderService.GetOrderQuery(orderId, userId);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<OrderNotFoundException>(
            () => _getOrderService.GetOrder(query));
    }

    [TestMethod]
    public async Task GetOrder_ShouldThrowOrderNotFoundException_WhenUserIdDoesNotMatch()
    {
        // Arrange
        var userId = "user-001";
        var otherUserId = "user-002";
        var order = CreateTestOrder(userId);

        _mockLoadOrderPort
            .Setup(x => x.FindById(It.IsAny<OrderId>()))
            .ReturnsAsync(order);

        var query = new GetOrderService.GetOrderQuery(order.Id.Value, otherUserId);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<OrderNotFoundException>(
            () => _getOrderService.GetOrder(query));
    }

    private static Order CreateTestOrder(string userId)
    {
        var items = new List<OrderItem>
        {
            new(new DishId("dish-001"), "宫保鸡丁", 2, 25.00m)
        };
        var deliveryInfo = new DeliveryInfo("张三", "13800138000", "北京市朝阳区某某街道123号");

        return new Order(
            new UserId(userId),
            new MerchantId("merchant-001"),
            items,
            deliveryInfo,
            "少辣");
    }
}