using CopilotPracticeApi.Api.DTOs.Invoices;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private static readonly List<InvoiceDto> Invoices =
    [
        new(1, 1, 119.98m, new DateOnly(2026, 6, 11), "Sent"),
        new(2, 2, 44.97m, new DateOnly(2026, 6, 12), "Paid"),
        new(3, 3, 39.99m, new DateOnly(2026, 6, 13), "Sent")
    ];

    [HttpGet]
    public ActionResult<IEnumerable<InvoiceDto>> GetAll()
    {
        return Ok(Invoices);
    }

    [HttpGet("{id:int}")]
    public ActionResult<InvoiceDto> GetById(int id)
    {
        var invoice = Invoices.FirstOrDefault(value => value.Id == id);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost]
    public ActionResult<InvoiceDto> Create(CreateInvoiceDto request)
    {
        var invoice = new InvoiceDto(
            Id: Invoices.Count == 0 ? 1 : Invoices.Max(value => value.Id) + 1,
            OrderId: request.OrderId,
            Amount: request.Amount,
            DueDate: request.DueDate,
            Status: "Draft");

        Invoices.Add(invoice);

        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateInvoiceDto request)
    {
        var index = Invoices.FindIndex(value => value.Id == id);
        if (index < 0)
        {
            return NotFound();
        }

        Invoices[index] = new InvoiceDto(id, request.OrderId, request.Amount, request.DueDate, request.Status);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var invoice = Invoices.FirstOrDefault(value => value.Id == id);
        if (invoice is null)
        {
            return NotFound();
        }

        Invoices.Remove(invoice);
        return NoContent();
    }
}
