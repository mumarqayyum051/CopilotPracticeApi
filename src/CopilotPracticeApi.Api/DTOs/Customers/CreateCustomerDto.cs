namespace CopilotPracticeApi.Api.DTOs.Customers;

public record CreateCustomerDto(
    string Name,
    string Email,
    string Phone);
