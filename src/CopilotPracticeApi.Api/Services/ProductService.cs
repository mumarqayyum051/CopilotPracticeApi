using CopilotPracticeApi.Api.DTOs.Products;
using CopilotPracticeApi.Api.Repositories;

namespace CopilotPracticeApi.Api.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Product ID must be greater than 0.", nameof(id));
        }

        return await _repository.GetByIdAsync(id);
    }

    public async Task<ProductDto> AddProductAsync(string name, decimal price, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentException("Product price must be greater than 0.", nameof(price));
        }

        var product = new ProductDto(Id: 0, Name: name, Price: price, IsActive: isActive);
        return await _repository.AddAsync(product);
    }
}
