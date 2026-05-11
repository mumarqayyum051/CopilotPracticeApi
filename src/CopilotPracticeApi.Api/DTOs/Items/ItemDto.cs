namespace CopilotPracticeApi.Api.DTOs.Items;

public record ItemDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity);
