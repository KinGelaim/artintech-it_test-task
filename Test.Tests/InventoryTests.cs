using System.Data.SqlTypes;

namespace Test.Tests;

public sealed class InventoryTests
{
    private readonly static int _inventoryMaxWeight = 100;

    [Fact]
    public void AddItem_WhenListIsEmpty_AndMaxWeightIsNotExceeded()
    {
        // Arrange
        var inventory = CreateValidInventory();
        var item = CreateItem();

        // Act
        var result = inventory.AddItem(item);

        // Assert
        Assert.True(result);
        Assert.Single(inventory.GetAllItems());
    }

    [Fact]
    public void AddItem_WhenListIsNotEmpty_AndNamesDoNotMatch_AndMaxWeightIsNotExceeded()
    {
        // Arrange
        var inventory = CreateValidInventory();
        inventory.AddItem(new Item("Test 2", 1));

        var item = CreateItem();

        // Act
        var result = inventory.AddItem(item);

        // Assert
        Assert.True(result);
        Assert.Equal(2, inventory.GetAllItems().Count);
    }

    [Fact]
    public void AddItem_WhenListIsNotEmpty_AndNamesMatches_AndMaxWeightIsNotExceeded()
    {
        // Arrange
        var item1 = CreateItem();
        var item2 = CreateItem();

        var inventory = CreateValidInventory();
        inventory.AddItem(item1);

        // Act
        var result = inventory.AddItem(item2);

        // Assert
        Assert.True(result);

        var allItems = inventory.GetAllItems();
        Assert.Single(allItems);
        Assert.Equal(2, allItems[0].Weight);
    }

    [Fact]
    public void AddItem_WhenListIsEmpty_AndMaxWeightIsExceeded()
    {
        // Arrange
        var inventory = CreateValidInventory();
        var item = CreateItem(_inventoryMaxWeight + 1);

        // Act
        var result = inventory.AddItem(item);

        // Assert
        Assert.False(result);
        Assert.Empty(inventory.GetAllItems());
    }

    [Fact]
    public void AddItem_WhenListIsNotEmpty_AndMaxWeightIsExceeded()
    {
        // Arrange
        var inventory = CreateValidInventory();
        inventory.AddItem(new Item("Test 2", _inventoryMaxWeight));

        var item = CreateItem();

        // Act
        var result = inventory.AddItem(item);

        // Assert
        Assert.False(result);
        Assert.Single(inventory.GetAllItems());
    }

    [Fact]
    public void RemoveItem_ReturnsTrue_WhenSuccessfulDeletion()
    {
        // Arrange
        var item = CreateItem();
        var inventory = CreateValidInventory();
        inventory.AddItem(item);

        // Act
        var result = inventory.RemoveItem(item);

        // Assert
        Assert.True(result);
        Assert.Empty(inventory.GetAllItems());
    }

    [Fact]
    public void RemoveItem_ReturnsFalse_WhenItemIsNotExists()
    {
        // Arrange
        var inventory = CreateValidInventory();
        var item = CreateItem();

        // Act
        var result = inventory.RemoveItem(item);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SearchItems_ReturnsEmptyList_WhenSubstringIsNullOrWhiteSpace(string substring)
    {
        // Arrange
        var item = CreateItem();

        var inventory = CreateValidInventory();
        inventory.AddItem(item);

        // Act
        var result = inventory.SearchItems(substring);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void SearchItems_ReturnsEmptyList_WhenInventoryIsEmpty()
    {
        // Arrange
        var inventory = CreateValidInventory();

        // Act
        var result = inventory.SearchItems("Test");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void SearchItems_ReturnsSearchResult_WhenCompleteMath()
    {
        // Arrange
        var name = "Test 1";
        var item = new Item(name, 1);

        var inventory = CreateValidInventory();
        inventory.AddItem(item);

        // Act
        var result = inventory.SearchItems(name);

        // Assert
        Assert.Single(result);
    }

    [Theory]
    [InlineData("Test 2", 1)]
    [InlineData("Test", 3)]
    [InlineData("st", 3)]
    [InlineData("st 3", 1)]
    public void SearchItems_ReturnsSearchResult(string substring, int expectedResult)
    {
        // Arrange
        var item1 = new Item("Test 1", 1);
        var item2 = new Item("Test 2", 1);
        var item3 = new Item("Test 3", 1);

        var inventory = CreateValidInventory();
        inventory.AddItem(item1);
        inventory.AddItem(item2);
        inventory.AddItem(item3);

        // Act
        var result = inventory.SearchItems(substring);

        // Assert
        Assert.Equal(expectedResult, result.Count);
    }

    [Fact]
    public void GetAllItems_ReturnsAllItems()
    {
        // Arrange
        var item1 = new Item("Test 1", 1);
        var item2 = new Item("Test 2", 1);

        var inventory = CreateValidInventory();
        inventory.AddItem(item1);
        inventory.AddItem(item2);

        // Act
        var result = inventory.GetAllItems();

        // Assert
        Assert.Contains(item1, result);
        Assert.Contains(item2, result);
    }

    private static Inventory CreateValidInventory()
    {
        return new Inventory(_inventoryMaxWeight);
    }

    private static Item CreateItem(int weight = 1)
    {
        return new Item("Test", weight);
    }
}