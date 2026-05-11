using CopilotPracticeApi.Api.Controllers;
using CopilotPracticeApi.Api.DTOs.Invoices;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Tests.Controllers;

public class InvoicesControllerTests
{
    [Fact]
    public void GetAll_ReturnsSeedInvoices()
    {
        var controller = new InvoicesController();

        var result = controller.GetAll();

        var invoices = Assert.IsType<ActionResult<IEnumerable<InvoiceDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(invoices.Result);
        var values = Assert.IsAssignableFrom<IEnumerable<InvoiceDto>>(okResult.Value);
        Assert.NotEmpty(values);
    }

    [Fact]
    public void Create_ReturnsCreatedInvoice()
    {
        var controller = new InvoicesController();
        var request = new CreateInvoiceDto(OrderId: 1, Amount: 149.98m, DueDate: new DateOnly(2026, 6, 1));

        var result = controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var invoice = Assert.IsType<InvoiceDto>(created.Value);
        Assert.Equal(149.98m, invoice.Amount);
        Assert.Equal("Draft", invoice.Status);
    }
}
