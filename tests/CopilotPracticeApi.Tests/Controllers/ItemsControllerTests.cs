using CopilotPracticeApi.Api.Controllers;
using CopilotPracticeApi.Api.DTOs.Items;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Tests.Controllers;

public class ItemsControllerTests
{
    [Fact]
    public void GetById_ReturnsSeedItem()
    {
        var controller = new ItemsController();

        var result = controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var item = Assert.IsType<ItemDto>(okResult.Value);
        Assert.Equal(1, item.Id);
        Assert.True(item.Price > 0);
    }

    [Fact]
    public void Create_ReturnsCreatedItem()
    {
        var controller = new ItemsController();
        var request = new CreateItemDto("Practice Keyboard", "Mechanical keyboard", 89.99m, 12);

        var result = controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var item = Assert.IsType<ItemDto>(created.Value);
        Assert.Equal("Practice Keyboard", item.Name);
        Assert.Equal(12, item.StockQuantity);
    }
}
