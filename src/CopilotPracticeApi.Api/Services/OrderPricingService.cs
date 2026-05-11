using CopilotPracticeApi.Api.DTOs.Orders;

namespace CopilotPracticeApi.Api.Services;

public class OrderPricingService
{
    private const decimal DefaultTaxRate = 0.08m; // 8% tax
    private const decimal DefaultShippingCost = 10.00m;
    private const decimal FreeShippingThreshold = 100.00m;

    /// <summary>
    /// Calculates the subtotal of an order based on all items and their quantities.
    /// </summary>
    public decimal CalculateSubtotal(IReadOnlyList<OrderItemDto> items)
    {
        if (items == null || items.Count == 0)
        {
            return 0m;
        }

        return items.Sum(item => item.UnitPrice * item.Quantity);
    }

    /// <summary>
    /// Calculates the discount amount. Can be overridden for custom discount logic.
    /// Currently returns 0 - implement business-specific discount rules as needed.
    /// </summary>
    public decimal CalculateDiscount(decimal subtotal, int? customerId = null)
    {
        // Example: Apply 10% discount for subtotal over $500
        if (subtotal >= 500m)
        {
            return subtotal * 0.10m;
        }

        return 0m;
    }

    /// <summary>
    /// Calculates the tax amount based on the subtotal after discount.
    /// </summary>
    public decimal CalculateTax(decimal subtotalAfterDiscount)
    {
        return subtotalAfterDiscount * DefaultTaxRate;
    }

    /// <summary>
    /// Calculates the shipping cost. Free shipping for orders over the threshold.
    /// </summary>
    public decimal CalculateShipping(decimal subtotal)
    {
        if (subtotal >= FreeShippingThreshold)
        {
            return 0m;
        }

        return DefaultShippingCost;
    }

    /// <summary>
    /// Calculates the grand total of an order (subtotal - discount + tax + shipping).
    /// </summary>
    public decimal CalculateGrandTotal(IReadOnlyList<OrderItemDto> items)
    {
        var subtotal = CalculateSubtotal(items);
        var discount = CalculateDiscount(subtotal);
        var subtotalAfterDiscount = subtotal - discount;
        var tax = CalculateTax(subtotalAfterDiscount);
        var shipping = CalculateShipping(subtotal);

        return subtotalAfterDiscount + tax + shipping;
    }
}
