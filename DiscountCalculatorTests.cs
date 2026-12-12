using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    // 1. Standard discount: 10% of 1000 is 100; final price is 900.
    [Fact]
    public void CalculateFinalPrice_WithTenPercentDiscount_Returns900()
    {
        decimal result = _calculator.CalculateFinalPrice(1000m, 10m);
        Assert.Equal(900m, result);
    }

    // 2. Zero discount: final price must remain unchanged.
    [Fact]
    public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
    {
        decimal result = _calculator.CalculateFinalPrice(1000m, 0m);
        Assert.Equal(1000m, result);
    }

    // 3. Discount above 100% is invalid.
    [Fact]
    public void CalculateFinalPrice_WithDiscountAbove100_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(1000m, 120m));
    }

    // 4. Negative original price is invalid (validation present in supplied class).
    [Fact]
    public void CalculateFinalPrice_WithNegativePrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(-100m, 10m));
    }
}
