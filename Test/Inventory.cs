using Test.Validators;

namespace Test;

internal sealed class Inventory
{
    private readonly List<Item> _items = [];
    private readonly int _maxWeight;

    private readonly Lock _lock = new();

    private int AllItemsWeight
    {
        get
        {
            lock (_lock)
            {
                return _items.Sum(item => item.Weight);
            }
        }
    }
    public Inventory(int maxWeight)
    {
        InventoryValidator.ValidateMaxWeight(maxWeight);
        _maxWeight = maxWeight;
    }

    public bool AddItem(Item item)
    {
        lock (_lock)
        {
            var newTotalWeight = AllItemsWeight;

            newTotalWeight += item.Weight;
            if (newTotalWeight > _maxWeight)
            {
                return false;
            }

            var existingItem = _items.FirstOrDefault(i => i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));

            if (existingItem is not null)
            {
                existingItem.AddWeight(item.Weight);
            }
            else
            {
                _items.Add(item);
            }

            return true;
        }
    }

    public bool RemoveItem(Item item)
    {
        lock (_lock)
        {
            return _items.Remove(item);
        }
    }

    public IReadOnlyList<Item> SearchItems(string substring)
    {
        if (string.IsNullOrWhiteSpace(substring))
        {
            return [];
        }

        lock (_lock)
        {
            var results = _items
                .Where(item => item.Name.Contains(substring))
                .ToList();
            return results.AsReadOnly();
        }
    }

    public IReadOnlyList<Item> GetAllItems()
    {
        lock (_lock)
        {
            return _items.AsReadOnly();
        }
    }
}