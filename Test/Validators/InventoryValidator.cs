namespace Test.Validators;

internal static class InventoryValidator
{
    public static void ValidateMaxWeight(double maxWeight)
    {
        if (maxWeight <= 0)
        {
            throw new ArgumentOutOfRangeException("Максимальный вес должен быть положительным", nameof(maxWeight));
        }
    }
}