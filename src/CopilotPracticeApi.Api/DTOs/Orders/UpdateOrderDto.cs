namespace CopilotPracticeApi.Api.DTOs.Orders;

public record UpdateOrderDto(
    int CustomerId,
    string Status,
    IReadOnlyList<CreateOrderItemDto> Items);
