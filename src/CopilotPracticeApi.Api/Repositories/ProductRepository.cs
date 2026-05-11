using CopilotPracticeApi.Api.DTOs.Products;

namespace CopilotPracticeApi.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private static readonly List<ProductDto> Products =
    [
        new(1, "Laptop", 999.99m, true),
        new(2, "Mouse", 29.99m, true),
        new(3, "Keyboard", 79.99m, true),
        new(4, "Monitor", 249.99m, false)
    ];

    public Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        return Task.FromResult(Products.AsEnumerable());
    }

    public Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }

    public Task<ProductDto> AddAsync(ProductDto product)
    {
        var newProduct = new ProductDto(
            Id: Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1,
            Name: product.Name,
            Price: product.Price,
            IsActive: product.IsActive);

        Products.Add(newProduct);
        return Task.FromResult(newProduct);
    }
}
