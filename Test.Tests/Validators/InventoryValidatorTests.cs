using Test.Validators;

namespace Test.Tests.Validators;

public sealed class InventoryValidatorTests
{
    [Fact]
    public void Success()
    {
        // Arrange
        var maxWeight = 1;

        // Act
        InventoryValidator.ValidateMaxWeight(maxWeight);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void ThrowException_WhenMaxWeightIsNullOrNegative(int maxWeight)
    {
        // Act and assert
        Assert.Throws<ArgumentOutOfRangeException>(() => InventoryValidator.ValidateMaxWeight(maxWeight));
    }
}