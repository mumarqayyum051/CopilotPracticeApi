namespace CopilotPracticeApi.Api.DTOs.Orders;

public record OrderItemDto(
    int ItemId,
    string ItemName,
    int Quantity,
    decimal UnitPrice);
