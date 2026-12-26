using System.ComponentModel.DataAnnotations;
using ProductAPI.DTOs;
using Xunit;

namespace ProductAPI.Tests;

public class ProductValidationTests
{
    private static ProductDto CreateValidProduct()
    {
        return new ProductDto
        {
            Name = "Laptop",
            Description = "Test product",
            Price = 45000m,
            Stock = 10
        };
    }

    private static bool IsValid(ProductDto product)
    {
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            product,
            new ValidationContext(product),
            results,
            validateAllProperties: true);
    }

    [Fact]
    public void ValidProduct_ShouldPass()
    {
        Assert.True(IsValid(CreateValidProduct()));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public void InvalidName_ShouldFail(string name)
    {
        var product = CreateValidProduct();
        product.Name = name;

        Assert.False(IsValid(product));
    }

    [Theory]
    [InlineData(-100)]
    [InlineData(0)]
    [InlineData(10000001)]
    public void InvalidPrice_ShouldFail(int price)
    {
        var product = CreateValidProduct();
        product.Price = price;

        Assert.False(IsValid(product));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100001)]
    public void InvalidStock_ShouldFail(int stock)
    {
        var product = CreateValidProduct();
        product.Stock = stock;

        Assert.False(IsValid(product));
    }

    [Fact]
    public void ZeroStock_ShouldPass()
    {
        var product = CreateValidProduct();
        product.Stock = 0;

        Assert.True(IsValid(product));
    }

    [Fact]
    public void LongDescription_ShouldFail()
    {
        var product = CreateValidProduct();
        product.Description = new string('A', 501);

        Assert.False(IsValid(product));
    }

    [Fact]
    public void LongName_ShouldFail()
    {
        var product = CreateValidProduct();
        product.Name = new string('A', 101);

        Assert.False(IsValid(product));
    }
}
