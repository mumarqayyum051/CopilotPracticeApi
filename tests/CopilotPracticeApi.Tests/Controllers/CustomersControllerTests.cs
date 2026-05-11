using CopilotPracticeApi.Api.Controllers;
using CopilotPracticeApi.Api.DTOs.Customers;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Tests.Controllers;

public class CustomersControllerTests
{
    [Fact]
    public void GetAll_ReturnsSeedCustomers()
    {
        var controller = new CustomersController();

        var result = controller.GetAll();

        var customers = Assert.IsType<ActionResult<IEnumerable<CustomerDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(customers.Result);
        var values = Assert.IsAssignableFrom<IEnumerable<CustomerDto>>(okResult.Value);
        Assert.NotEmpty(values);
    }

    [Fact]
    public void Create_ReturnsCreatedCustomer()
    {
        var controller = new CustomersController();
        var request = new CreateCustomerDto("Grace Hopper", "grace@example.com", "555-0100");

        var result = controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var customer = Assert.IsType<CustomerDto>(created.Value);
        Assert.Equal("Grace Hopper", customer.Name);
        Assert.True(customer.Id > 0);
    }
}
