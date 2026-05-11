using CopilotPracticeApi.Api.Controllers;
using CopilotPracticeApi.Api.DTOs.Orders;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Tests.Controllers;

public class OrdersControllerTests
{
    [Fact]
    public void GetById_ReturnsSeedOrder()
    {
        var controller = new OrdersController();

        var result = controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var order = Assert.IsType<OrderDto>(okResult.Value);
        Assert.Equal(1, order.Id);
        Assert.NotEmpty(order.Items);
    }

    [Fact]
    public void Create_ReturnsCreatedOrder()
    {
        var controller = new OrdersController();
        var request = new CreateOrderDto(
            CustomerId: 1,
            Items: [new CreateOrderItemDto(ItemId: 1, Quantity: 2)]);

        var result = controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var order = Assert.IsType<OrderDto>(created.Value);
        Assert.Equal(1, order.CustomerId);
        Assert.Single(order.Items);
    }
}
