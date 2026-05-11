namespace CopilotPracticeApi.Api.DTOs.Products;

public record ProductDto(
    int Id,
    string Name,
    decimal Price,
    bool IsActive);
