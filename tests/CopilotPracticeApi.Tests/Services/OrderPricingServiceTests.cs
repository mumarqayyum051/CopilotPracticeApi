using CopilotPracticeApi.Api.DTOs.Orders;
using CopilotPracticeApi.Api.Services;

namespace CopilotPracticeApi.Tests.Services;

public class OrderPricingServiceTests
{
    private readonly OrderPricingService _service = new();

    #region CalculateSubtotal Tests

    [Fact]
    public void CalculateSubtotal_EmptyItems_ReturnsZero()
    {
        // Arrange
        var items = new List<OrderItemDto>();

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateSubtotal_NullItems_ReturnsZero()
    {
        // Arrange
        IReadOnlyList<OrderItemDto>? items = null;

        // Act
        var result = _service.CalculateSubtotal(items!);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateSubtotal_SingleItem_ReturnsCorrectAmount()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Laptop", 1, 999.99m)
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(999.99m, result);
    }

    [Fact]
    public void CalculateSubtotal_MultipleItems_ReturnsCorrectSum()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Laptop", 1, 999.99m),
            new(2, "Mouse", 2, 29.99m),
            new(3, "Keyboard", 3, 79.99m)
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        // (1 * 999.99) + (2 * 29.99) + (3 * 79.99) = 999.99 + 59.98 + 239.97 = 1299.94
        Assert.Equal(1299.94m, result);
    }

    [Fact]
    public void CalculateSubtotal_LargeQuantities_ReturnsCorrectAmount()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Widget", 100, 10.50m)
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(1050.00m, result);
    }

    #endregion

    #region CalculateDiscount Tests

    [Fact]
    public void CalculateDiscount_SubtotalBelowThreshold_ReturnsZero()
    {
        // Arrange
        var subtotal = 250.00m;

        // Act
        var result = _service.CalculateDiscount(subtotal);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateDiscount_SubtotalAt500_Returns10Percent()
    {
        // Arrange
        var subtotal = 500.00m;

        // Act
        var result = _service.CalculateDiscount(subtotal);

        // Assert
        Assert.Equal(50.00m, result); // 10% of 500
    }

    [Fact]
    public void CalculateDiscount_SubtotalAbove500_Returns10Percent()
    {
        // Arrange
        var subtotal = 1000.00m;

        // Act
        var result = _service.CalculateDiscount(subtotal);

        // Assert
        Assert.Equal(100.00m, result); // 10% of 1000
    }

    [Fact]
    public void CalculateDiscount_ZeroSubtotal_ReturnsZero()
    {
        // Arrange
        var subtotal = 0m;

        // Act
        var result = _service.CalculateDiscount(subtotal);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateDiscount_WithCustomerId_ReturnsCorrectDiscount()
    {
        // Arrange
        var subtotal = 600.00m;
        var customerId = 123;

        // Act
        var result = _service.CalculateDiscount(subtotal, customerId);

        // Assert
        Assert.Equal(60.00m, result); // 10% of 600
    }

    #endregion

    #region CalculateTax Tests

    [Fact]
    public void CalculateTax_ZeroAmount_ReturnsZero()
    {
        // Arrange
        var subtotalAfterDiscount = 0m;

        // Act
        var result = _service.CalculateTax(subtotalAfterDiscount);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTax_Amount100_ReturnsCorrectTax()
    {
        // Arrange
        var subtotalAfterDiscount = 100.00m;

        // Act
        var result = _service.CalculateTax(subtotalAfterDiscount);

        // Assert
        Assert.Equal(8.00m, result); // 8% tax
    }

    [Fact]
    public void CalculateTax_Amount250_ReturnsCorrectTax()
    {
        // Arrange
        var subtotalAfterDiscount = 250.00m;

        // Act
        var result = _service.CalculateTax(subtotalAfterDiscount);

        // Assert
        Assert.Equal(20.00m, result); // 8% of 250
    }

    [Fact]
    public void CalculateTax_LargeAmount_ReturnsCorrectTax()
    {
        // Arrange
        var subtotalAfterDiscount = 1000.00m;

        // Act
        var result = _service.CalculateTax(subtotalAfterDiscount);

        // Assert
        Assert.Equal(80.00m, result); // 8% of 1000
    }

    #endregion

    #region CalculateShipping Tests

    [Fact]
    public void CalculateShipping_SubtotalBelowThreshold_ReturnsDefaultShippingCost()
    {
        // Arrange
        var subtotal = 50.00m;

        // Act
        var result = _service.CalculateShipping(subtotal);

        // Assert
        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void CalculateShipping_SubtotalAt100_ReturnsFreeShipping()
    {
        // Arrange
        var subtotal = 100.00m;

        // Act
        var result = _service.CalculateShipping(subtotal);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateShipping_SubtotalAbove100_ReturnsFreeShipping()
    {
        // Arrange
        var subtotal = 150.00m;

        // Act
        var result = _service.CalculateShipping(subtotal);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateShipping_SubtotalJustBelow100_ReturnsDefaultShippingCost()
    {
        // Arrange
        var subtotal = 99.99m;

        // Act
        var result = _service.CalculateShipping(subtotal);

        // Assert
        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void CalculateShipping_ZeroSubtotal_ReturnsDefaultShippingCost()
    {
        // Arrange
        var subtotal = 0m;

        // Act
        var result = _service.CalculateShipping(subtotal);

        // Assert
        Assert.Equal(10.00m, result);
    }

    #endregion

    #region CalculateGrandTotal Tests

    [Fact]
    public void CalculateGrandTotal_EmptyItems_ReturnsShippingCost()
    {
        // Arrange
        var items = new List<OrderItemDto>();

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 0, Discount: 0, Tax: 0, Shipping: 10
        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void CalculateGrandTotal_SingleItemBelowThreshold_IncludesShipping()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Laptop", 1, 99.99m)
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 99.99, Discount: 0, Tax: 7.9992, Shipping: 10
        var expected = 99.99m + 0m + (99.99m * 0.08m) + 10.00m;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateGrandTotal_ItemsAboveFreeShippingThreshold_NoShipping()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Laptop", 1, 999.99m)
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 999.99, Discount: 99.999 (10% since >= 500), Tax: (999.99 - 99.999) * 0.08
        var subtotal = 999.99m;
        var discount = 99.999m;
        var afterDiscount = subtotal - discount;
        var tax = afterDiscount * 0.08m;
        var expected = afterDiscount + tax + 0m; // Free shipping
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateGrandTotal_MultipleItemsWithDiscount_CalculatesCorrectly()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Product A", 1, 300.00m),
            new(2, "Product B", 1, 250.00m)
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 550, Discount: 55 (10% since >= 500), After discount: 495
        // Tax: 495 * 0.08 = 39.6, Shipping: 0 (>= 100)
        var subtotal = 550.00m;
        var discount = 55.00m;
        var afterDiscount = subtotal - discount;
        var tax = afterDiscount * 0.08m;
        var shipping = 0m; // 550 >= 100
        var expected = afterDiscount + tax + shipping;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateGrandTotal_SmallOrder_IncludesAllCharges()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Item", 1, 25.00m)
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 25, Discount: 0, Tax: 2, Shipping: 10
        var expected = 25.00m + 0m + 2.00m + 10.00m;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateGrandTotal_LargeOrderWithDiscount_CalculatesCorrectly()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Expensive Item", 2, 400.00m) // Total: 800
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        // Subtotal: 800, Discount: 80 (10% since >= 500), After: 720
        // Tax: 720 * 0.08 = 57.6, Shipping: 0 (800 >= 100)
        var subtotal = 800.00m;
        var discount = 80.00m;
        var afterDiscount = subtotal - discount;
        var tax = afterDiscount * 0.08m;
        var shipping = 0m;
        var expected = afterDiscount + tax + shipping;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateGrandTotal_ComplexScenario_CalculatesCorrectly()
    {
        // Arrange
        var items = new List<OrderItemDto>
        {
            new(1, "Laptop", 1, 999.99m),
            new(2, "Mouse", 3, 29.99m),
            new(3, "Cable", 5, 9.99m)
        };

        // Act
        var result = _service.CalculateGrandTotal(items);

        // Assert
        var subtotal = (1 * 999.99m) + (3 * 29.99m) + (5 * 9.99m);
        var discount = subtotal * 0.10m; // >= 500, apply 10% discount
        var afterDiscount = subtotal - discount;
        var tax = afterDiscount * 0.08m;
        var shipping = 0m; // subtotal >= 100
        var expected = afterDiscount + tax + shipping;
        Assert.Equal(expected, result);
    }

    #endregion
}
