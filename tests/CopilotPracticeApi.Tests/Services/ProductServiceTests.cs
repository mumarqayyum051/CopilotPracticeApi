using CopilotPracticeApi.Api.DTOs.Products;
using CopilotPracticeApi.Api.Repositories;
using CopilotPracticeApi.Api.Services;

namespace CopilotPracticeApi.Tests.Services;

public class ProductServiceTests
{
    private readonly ProductRepository _repository = new();

    [Fact]
    public async Task GetAllProductsAsync_ReturnsAllProducts()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act
        var result = await service.GetAllProductsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
    {
        // Arrange
        var service = new ProductService(_repository);
        var productId = 1;

        // Act
        var result = await service.GetProductByIdAsync(productId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);
        Assert.NotEmpty(result.Name);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var service = new ProductService(_repository);
        var productId = 9999;

        // Act
        var result = await service.GetProductByIdAsync(productId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithInvalidId_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);
        var invalidId = 0;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetProductByIdAsync(invalidId));
    }

    [Fact]
    public async Task GetProductByIdAsync_WithNegativeId_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);
        var invalidId = -5;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetProductByIdAsync(invalidId));
    }

    [Fact]
    public async Task AddProductAsync_WithValidData_ReturnsProduct()
    {
        // Arrange
        var service = new ProductService(_repository);
        var name = "New Product";
        var price = 99.99m;
        var isActive = true;

        // Act
        var result = await service.AddProductAsync(name, price, isActive);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(price, result.Price);
        Assert.Equal(isActive, result.IsActive);
    }

    [Fact]
    public async Task AddProductAsync_WithNullName_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync(null!, 99.99m, true));
    }

    [Fact]
    public async Task AddProductAsync_WithEmptyName_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync(string.Empty, 99.99m, true));
    }

    [Fact]
    public async Task AddProductAsync_WithWhitespaceName_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync("   ", 99.99m, true));
    }

    [Fact]
    public async Task AddProductAsync_WithPriceZero_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync("Product", 0m, true));
    }

    [Fact]
    public async Task AddProductAsync_WithNegativePrice_ThrowsException()
    {
        // Arrange
        var service = new ProductService(_repository);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync("Product", -10.50m, true));
    }

    [Fact]
    public async Task AddProductAsync_WithInactiveProduct_ReturnsProduct()
    {
        // Arrange
        var service = new ProductService(_repository);
        var name = "Discontinued Product";
        var price = 49.99m;
        var isActive = false;

        // Act
        var result = await service.AddProductAsync(name, price, isActive);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsActive);
    }
}
