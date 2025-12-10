using DeveloperCodePairing.Api.Adapter;
using System.Text.Json;

namespace DeveloperCodePairing.Tests.Integration.Controllers;

[TestClass]
public class GetOrderControllerTests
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
    public async Task GetOrder_ShouldSucceed_WithValidOrderId()
    {
        // Arrange - First create an order
        var createRequest = new CreateOrderAdapter.CreateOrderRequest(
            "merchant-001",
            new List<CreateOrderAdapter.OrderItemRequest> { CreateValidOrderItem() },
            CreateValidDeliveryInfo(),
            "少辣");

        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", createRequest);
        createResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var createContent = await createResponse.Content.ReadAsStringAsync();
        var createResult = JsonSerializer.Deserialize<CreateOrderResponse>(createContent, _jsonOptions);
        var orderId = createResult!.Data.OrderId;

        // Act - Get the order
        var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");

        // Assert
        getResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        var getContent = await getResponse.Content.ReadAsStringAsync();
        var getResult = JsonSerializer.Deserialize<GetOrderResponse>(getContent, _jsonOptions);

        getResult.Should().NotBeNull();
        getResult!.Code.Should().Be(0);
        getResult.Message.Should().Be("订单获取成功");
        getResult.Data.OrderId.Should().Be(orderId);
        getResult.Data.MerchantId.Should().Be("merchant-001");
        getResult.Data.Items.Should().HaveCount(1);
        getResult.Data.Items[0].DishId.Should().Be("dish-001");
        getResult.Data.Items[0].DishName.Should().Be("宫保鸡丁");
        getResult.Data.Items[0].Quantity.Should().Be(2);
        getResult.Data.Items[0].Price.Should().Be(25.00m);
        getResult.Data.DeliveryInfo.RecipientName.Should().Be("张三");
        getResult.Data.DeliveryInfo.RecipientPhone.Should().Be("13800138000");
        getResult.Data.DeliveryInfo.Address.Should().Be("北京市朝阳区xxx街道xxx号");
        getResult.Data.Remark.Should().Be("少辣");
        getResult.Data.Status.Should().Be("PendingPayment");
        getResult.Data.Pricing.ItemsTotal.Should().Be(50.00m);
        getResult.Data.Pricing.PackagingFee.Should().Be(1.00m);
        getResult.Data.Pricing.DeliveryFee.Should().Be(3.00m);
        getResult.Data.Pricing.FinalAmount.Should().Be(54.00m);
    }

    [TestMethod]
    public async Task GetOrder_ShouldReturnNotFound_WithNonExistentOrderId()
    {
        // Arrange
        var nonExistentOrderId = "non-existent-order-id";

        // Act
        var response = await _client.GetAsync($"/api/v1/orders/{nonExistentOrderId}");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [TestMethod]
    public async Task GetOrder_ShouldReturnNotFound_WithInvalidOrderId()
    {
        // Arrange
        var invalidOrderId = "";

        // Act
        var response = await _client.GetAsync($"/api/v1/orders/{invalidOrderId}");

        // Assert
        // Empty string in route causes 405 MethodNotAllowed
        response.StatusCode.Should().BeOneOf(
            System.Net.HttpStatusCode.NotFound,
            System.Net.HttpStatusCode.BadRequest,
            System.Net.HttpStatusCode.MethodNotAllowed);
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
public class GetOrderResponse
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public GetOrderData Data { get; set; } = null!;
}

public class GetOrderData
{
    public string OrderId { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string MerchantId { get; set; } = string.Empty;
    public List<OrderItemData> Items { get; set; } = new();
    public DeliveryInfoData DeliveryInfo { get; set; } = null!;
    public string? Remark { get; set; }
    public string Status { get; set; } = string.Empty;
    public GetPricingData Pricing { get; set; } = null!;
    public string CreatedAt { get; set; } = string.Empty;
}

public class OrderItemData
{
    public string DishId { get; set; } = string.Empty;
    public string DishName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class DeliveryInfoData
{
    public string RecipientName { get; set; } = string.Empty;
    public string RecipientPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}