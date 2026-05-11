namespace CopilotPracticeApi.Api.DTOs.Orders;

public record OrderDto(
    int Id,
    int CustomerId,
    DateOnly OrderDate,
    string Status,
    decimal Total,
    IReadOnlyList<OrderItemDto> Items);
