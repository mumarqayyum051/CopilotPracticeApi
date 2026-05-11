namespace CopilotPracticeApi.Api.DTOs.Invoices;

public record CreateInvoiceDto(
    int OrderId,
    decimal Amount,
    DateOnly DueDate);
