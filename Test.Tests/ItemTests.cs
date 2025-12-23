namespace Test.Tests;

public sealed class ItemTests
{
    [Fact]
    public void CreateNewInstance()
    {
        // Arrange
        var name = "Test";
        var weight = 100;

        // Act
        var item = new Item(name, weight);

        // Assert
        Assert.Equal(name, item.Name);
        Assert.Equal(weight, item.Weight);
    }

    [Fact]
    public void SuccessfulWeightIncrease()
    {
        // Arrange
        var item = new Item("Test", 100);

        // Act
        item.AddWeight(200);

        // Assert
        Assert.Equal(300, item.Weight);
    }
}