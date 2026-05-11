namespace CopilotPracticeApi.Api.DTOs.Invoices;

public record UpdateInvoiceDto(
    int OrderId,
    decimal Amount,
    DateOnly DueDate,
    string Status);
