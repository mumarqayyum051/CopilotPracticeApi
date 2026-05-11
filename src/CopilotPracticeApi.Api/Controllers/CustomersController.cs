using CopilotPracticeApi.Api.DTOs.Customers;
using Microsoft.AspNetCore.Mvc;

namespace CopilotPracticeApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private static readonly List<CustomerDto> Customers =
    [
        new(1, "Ada Lovelace", "ada@example.com", "555-0101"),
        new(2, "Alan Turing", "alan@example.com", "555-0102")
    ];

    [HttpGet]
    public ActionResult<IEnumerable<CustomerDto>> GetAll()
    {
        return Ok(Customers);
    }

    [HttpGet("{id:int}")]
    public ActionResult<CustomerDto> GetById(int id)
    {
        var customer = Customers.FirstOrDefault(value => value.Id == id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public ActionResult<CustomerDto> Create(CreateCustomerDto request)
    {
        var customer = new CustomerDto(
            Id: Customers.Count == 0 ? 1 : Customers.Max(value => value.Id) + 1,
            Name: request.Name,
            Email: request.Email,
            Phone: request.Phone);

        Customers.Add(customer);

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateCustomerDto request)
    {
        var index = Customers.FindIndex(value => value.Id == id);
        if (index < 0)
        {
            return NotFound();
        }

        Customers[index] = new CustomerDto(id, request.Name, request.Email, request.Phone);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var customer = Customers.FirstOrDefault(value => value.Id == id);
        if (customer is null)
        {
            return NotFound();
        }

        Customers.Remove(customer);
        return NoContent();
    }
}
