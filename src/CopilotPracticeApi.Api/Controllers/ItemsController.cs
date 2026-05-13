using CopilotPracticeApi.Api.DTOs.Items;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<ItemDto> Items =
    [
        new(1, "USB-C Dock", "Compact dock with HDMI and Ethernet", 59.99m, 25),
        new(2, "Notebook", "Hardcover developer notebook", 14.99m, 100),
        new(3, "Wireless Charger", "Fast Qi wireless charging pad", 39.99m, 50)
    ];

    [HttpGet]
    public ActionResult<IEnumerable<ItemDto>> GetAll()
    {
        return Ok(Items);
    }

    [HttpGet("{id:int}")]
    public ActionResult<ItemDto> GetById(int id)
    {
        var item = Items.FirstOrDefault(value => value.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public ActionResult<ItemDto> Create(CreateItemDto request)
    {
        var item = new ItemDto(
            Id: Items.Count == 0 ? 1 : Items.Max(value => value.Id) + 1,
            Name: request.Name,
            Description: request.Description,
            Price: request.Price,
            StockQuantity: request.StockQuantity);

        Items.Add(item);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateItemDto request)
    {
        var index = Items.FindIndex(value => value.Id == id);
        if (index < 0)
        {
            return NotFound();
        }

        Items[index] = new ItemDto(id, request.Name, request.Description, request.Price, request.StockQuantity);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(value => value.Id == id);
        if (item is null)
        {
            return NotFound();
        }

        Items.Remove(item);
        return NoContent();
    }
}
