using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Application.Service;
using DeveloperCodePairing.Domain.Order;
using Moq;

namespace DeveloperCodePairing.Tests.Unit.Application.Service;

[TestClass]
public class CreateOrderServiceTests
{
    private Mock<ISaveOrderPort> _mockSaveOrderPort = null!;
    private CreateOrderService _createOrderService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockSaveOrderPort = new Mock<ISaveOrderPort>();
        _createOrderService = new CreateOrderService(_mockSaveOrderPort.Object);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldCreateAndSaveOrder()
    {
        // Arrange
        var item = new CreateOrderService.CreateOrderCommand.OrderItemDto(
            "dish-001", "宫保鸡丁", 2, 25.00m);
        var deliveryInfo = new CreateOrderService.CreateOrderCommand.DeliveryInfoDto(
            "张三", "13800138000", "北京市朝阳区某某街道123号");
        var command = new CreateOrderService.CreateOrderCommand(
            "user-001", "merchant-001", new List<CreateOrderService.CreateOrderCommand.OrderItemDto> { item },
            deliveryInfo, "少辣");

        // Act
        var result = await _createOrderService.CreateOrder(command);

        // Assert
        _mockSaveOrderPort.Verify(x => x.Save(It.IsAny<Order>()), Times.Once);

        // Verify the result
        result.Should().NotBeNull();
        result.OrderId.Should().NotBeEmpty();
        result.OrderNumber.Should().NotBeEmpty();
        result.Status.Should().Be("PendingPayment");
        result.Pricing.ItemsTotal.Should().Be(50.00m);
        result.Pricing.PackagingFee.Should().Be(1.00m);
        result.Pricing.DeliveryFee.Should().Be(3.00m);
        result.Pricing.FinalAmount.Should().Be(54.00m);
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [TestMethod]
    public async Task CreateOrder_WithNullRemark_ShouldCreateOrderSuccessfully()
    {
        // Arrange
        var item = new CreateOrderService.CreateOrderCommand.OrderItemDto(
            "dish-001", "宫保鸡丁", 1, 25.00m);
        var deliveryInfo = new CreateOrderService.CreateOrderCommand.DeliveryInfoDto(
            "张三", "13800138000", "北京市朝阳区某某街道123号");
        var command = new CreateOrderService.CreateOrderCommand(
            "user-001", "merchant-001", new List<CreateOrderService.CreateOrderCommand.OrderItemDto> { item },
            deliveryInfo, null);

        // Act
        var result = await _createOrderService.CreateOrder(command);

        // Assert
        _mockSaveOrderPort.Verify(x => x.Save(It.IsAny<Order>()), Times.Once);
        result.Should().NotBeNull();
        result.Status.Should().Be("PendingPayment");
    }

    [TestMethod]
    public async Task CreateOrder_ShouldCalculatePricingCorrectly()
    {
        // Arrange
        var items = new List<CreateOrderService.CreateOrderCommand.OrderItemDto>
        {
            new("dish-001", "宫保鸡丁", 2, 25.00m),  // 50.00
            new("dish-002", "鱼香肉丝", 1, 30.00m)   // 30.00
        };
        var deliveryInfo = new CreateOrderService.CreateOrderCommand.DeliveryInfoDto(
            "张三", "13800138000", "北京市朝阳区某某街道123号");
        var command = new CreateOrderService.CreateOrderCommand(
            "user-001", "merchant-001", items, deliveryInfo, "不要辣");

        // Act
        var result = await _createOrderService.CreateOrder(command);

        // Assert
        _mockSaveOrderPort.Verify(x => x.Save(It.IsAny<Order>()), Times.Once);
        result.Pricing.ItemsTotal.Should().Be(80.00m);  // 50.00 + 30.00
        result.Pricing.PackagingFee.Should().Be(1.00m);
        result.Pricing.DeliveryFee.Should().Be(3.00m);
        result.Pricing.FinalAmount.Should().Be(84.00m);  // 80.00 + 1.00 + 3.00
    }

    [TestMethod]
    public async Task CreateOrder_WithEmptyItems_ShouldThrowException()
    {
        // Arrange
        var deliveryInfo = new CreateOrderService.CreateOrderCommand.DeliveryInfoDto(
            "张三", "13800138000", "北京市朝阳区某某街道123号");
        var command = new CreateOrderService.CreateOrderCommand(
            "user-001", "merchant-001", new List<CreateOrderService.CreateOrderCommand.OrderItemDto>(),
            deliveryInfo, null);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _createOrderService.CreateOrder(command));
    }

    [TestMethod]
    public async Task CreateOrder_WithNullDeliveryInfo_ShouldThrowException()
    {
        // Arrange
        var item = new CreateOrderService.CreateOrderCommand.OrderItemDto(
            "dish-001", "宫保鸡丁", 1, 25.00m);
        var command = new CreateOrderService.CreateOrderCommand(
            "user-001", "merchant-001", new List<CreateOrderService.CreateOrderCommand.OrderItemDto> { item },
            null!, null);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<NullReferenceException>(
            () => _createOrderService.CreateOrder(command));
    }
}