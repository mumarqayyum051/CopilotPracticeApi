namespace CopilotPracticeApi.Api.DTOs.Customers;

public record CustomerDto(
    int Id,
    string Name,
    string Email,
    string Phone);
