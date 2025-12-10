using DeveloperCodePairing.Api.Adapter;
using System.Text.Json;

namespace DeveloperCodePairing.Tests.Integration.Controllers;

[TestClass]
public class CreateOrderControllerTests
{
    private CustomWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;
    private JsonSerializerOptions _jsonOptions = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [TestMethod]
    public async Task CreateOrder_ShouldSucceed_WithValidRequest()
    {
        // Arrange
        var request = CreateValidOrderRequest();

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CreateOrderResponse>(content, _jsonOptions);

        result.Should().NotBeNull();
        result!.Code.Should().Be(0);
        result.Message.Should().Be("订单创建成功");
        result.Data.OrderId.Should().NotBeEmpty();
        result.Data.OrderNumber.Should().NotBeEmpty().And.MatchRegex(@"\d{20}");
        result.Data.Status.Should().Be("PendingPayment");
        result.Data.Pricing.ItemsTotal.Should().Be(50.00m);
        result.Data.Pricing.PackagingFee.Should().Be(1.00m);
        result.Data.Pricing.DeliveryFee.Should().Be(3.00m);
        result.Data.Pricing.FinalAmount.Should().Be(54.00m);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithMissingMerchantId()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            null!, // missing merchantId
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            CreateValidDeliveryInfo(),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithMissingItems()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            null!, // missing items
            CreateValidDeliveryInfo(),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithEmptyItems()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest>(), // empty items
            CreateValidDeliveryInfo(),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithMissingDeliveryInfo()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            null!, // missing deliveryInfo
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithInvalidPhoneNumber()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            new CreateOrderAdapter.DeliveryInfoRequest("张三", "12345678901", "北京市朝阳区xxx街道xxx号"),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithTooLongRemark()
    {
        // Arrange
        var longRemark = new string('a', 201); // 201 characters
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            CreateValidDeliveryInfo(),
            longRemark);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithTooLongAddress()
    {
        // Arrange
        var longAddress = new string('a', 501); // 501 characters
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            new CreateOrderAdapter.DeliveryInfoRequest("张三", "13800138000", longAddress),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldReject_WithInvalidQuantity()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> {
                new CreateOrderAdapter.OrderItemRequest("dish-001", "宫保鸡丁", 0, 25.00m) // invalid quantity
            },
            CreateValidDeliveryInfo(),
            null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateOrder_ShouldSucceed_WithRemark()
    {
        // Arrange
        var request = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            CreateValidDeliveryInfo(),
            "少辣");

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
    }

    private static CreateOrderAdapter.CreateOrderRequest CreateValidOrderRequest()
    {
        return new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            CreateValidDeliveryInfo(),
            null);
    }

    private static CreateOrderAdapter.OrderItemRequest CreateValidOrderItem()
    {
        return new CreateOrderAdapter.OrderItemRequest("dish-001", "宫保鸡丁", 2, 25.00m);
    }

    private static CreateOrderAdapter.DeliveryInfoRequest CreateValidDeliveryInfo()
    {
        return new CreateOrderAdapter.DeliveryInfoRequest("张三", "13800138000", "北京市朝阳区xxx街道xxx号");
    }
}

// Response DTOs for deserialization
public class CreateOrderResponse
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public OrderData Data { get; set; } = null!;
}

public class OrderData
{
    public string OrderId { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public PricingData Pricing { get; set; } = null!;
    public string CreatedAt { get; set; } = string.Empty;
}

public class PricingData
{
    public decimal ItemsTotal { get; set; }
    public decimal PackagingFee { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal FinalAmount { get; set; }
}