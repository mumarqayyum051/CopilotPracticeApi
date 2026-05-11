using CopilotPracticeApi.Api.DTOs.Products;

namespace CopilotPracticeApi.Api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> AddAsync(ProductDto product);
}
