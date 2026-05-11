namespace CopilotPracticeApi.Api.DTOs.Orders;

public record CreateOrderDto(
    int CustomerId,
    IReadOnlyList<CreateOrderItemDto> Items);
