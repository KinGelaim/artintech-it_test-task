using Test.Validators;

namespace Test;

internal sealed class Item
{
    public string Name { get; private set; }
    public int Weight { get; private set; }

    public Item(string name, int weight)
    {
        ItemValidator.Validate(name, weight);

        Name = name;
        Weight = weight;
    }

    public void AddWeight(int weightToAdd)
    {
        ItemValidator.ValidateWeightToAdd(weightToAdd);

        Weight += weightToAdd;
    }
}