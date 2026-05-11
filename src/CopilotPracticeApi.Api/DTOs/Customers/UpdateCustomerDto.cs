namespace CopilotPracticeApi.Api.DTOs.Customers;

public record UpdateCustomerDto(
    string Name,
    string Email,
    string Phone);
