namespace CopilotPracticeApi.Api.DTOs.Items;

public record UpdateItemDto(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity);
