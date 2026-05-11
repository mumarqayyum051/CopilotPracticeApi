namespace CopilotPracticeApi.Api.DTOs.Items;

public record CreateItemDto(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity);
