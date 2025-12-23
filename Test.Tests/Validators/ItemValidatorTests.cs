using Test.Validators;

namespace Test.Tests.Validators;

public sealed class ItemValidatorTests
{
    private readonly string _name = "Test";
    private readonly int _weight = 100;

    [Fact]
    public void SuccessValidate()
    {
        // Act
        ItemValidator.Validate(_name, _weight);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_ThrowException_WhenNameIsNullOrWhiteSpace(string name)
    {
        // Act and assert
        Assert.Throws<ArgumentException>(() => ItemValidator.Validate(name, _weight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_ThrowException_WhenWeightIsNullOrNegative(int weight)
    {
        // Act and assert
        Assert.Throws<ArgumentOutOfRangeException>(() => ItemValidator.Validate(_name, weight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void ValidateWeightToAdd_ThrowException_WhenWeightIsNullOrNegative(int weight)
    {
        // Act and assert
        Assert.Throws<ArgumentOutOfRangeException>(() => ItemValidator.ValidateWeightToAdd(weight));
    }
}