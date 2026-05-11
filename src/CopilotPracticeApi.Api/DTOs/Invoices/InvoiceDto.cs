namespace CopilotPracticeApi.Api.DTOs.Invoices;

public record InvoiceDto(
    int Id,
    int OrderId,
    decimal Amount,
    DateOnly DueDate,
    string Status);
