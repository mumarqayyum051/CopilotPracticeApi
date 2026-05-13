using CopilotPracticeApi.Api.DTOs.Orders;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private static readonly List<OrderDto> Orders =
    [
        new(
            Id: 1,
            CustomerId: 1,
            OrderDate: new DateOnly(2026, 5, 11),
            Status: "Pending",
            Total: 119.98m,
            Items:
            [
                new OrderItemDto(1, "USB-C Dock", 2, 59.99m)
            ]),
        new(
            Id: 2,
            CustomerId: 2,
            OrderDate: new DateOnly(2026, 5, 12),
            Status: "Shipped",
            Total: 44.97m,
            Items:
            [
                new OrderItemDto(2, "Notebook", 3, 14.99m)
            ]),
        new(
            Id: 3,
            CustomerId: 1,
            OrderDate: new DateOnly(2026, 5, 13),
            Status: "Completed",
            Total: 39.99m,
            Items:
            [
                new OrderItemDto(3, "Wireless Charger", 1, 39.99m)
            ])
    ];

    [HttpGet]
    public ActionResult<IEnumerable<OrderDto>> GetAll()
    {
        return Ok(Orders);
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = Orders.FirstOrDefault(value => value.Id == id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public ActionResult<OrderDto> Create(CreateOrderDto request)
    {
        var orderItems = request.Items
            .Select(value => new OrderItemDto(value.ItemId, $"Item {value.ItemId}", value.Quantity, 10.00m))
            .ToList();

        var order = new OrderDto(
            Id: Orders.Count == 0 ? 1 : Orders.Max(value => value.Id) + 1,
            CustomerId: request.CustomerId,
            OrderDate: DateOnly.FromDateTime(DateTime.UtcNow),
            Status: "Pending",
            Total: orderItems.Sum(value => value.Quantity * value.UnitPrice),
            Items: orderItems);

        Orders.Add(order);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateOrderDto request)
    {
        var index = Orders.FindIndex(value => value.Id == id);
        if (index < 0)
        {
            return NotFound();
        }

        var orderItems = request.Items
            .Select(value => new OrderItemDto(value.ItemId, $"Item {value.ItemId}", value.Quantity, 10.00m))
            .ToList();

        Orders[index] = Orders[index] with
        {
            CustomerId = request.CustomerId,
            Status = request.Status,
            Total = orderItems.Sum(value => value.Quantity * value.UnitPrice),
            Items = orderItems
        };

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var order = Orders.FirstOrDefault(value => value.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        Orders.Remove(order);
        return NoContent();
    }
}
