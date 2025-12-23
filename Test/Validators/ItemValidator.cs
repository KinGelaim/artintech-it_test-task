namespace Test.Validators;

internal static class ItemValidator
{
    public static void Validate(string name, double weight)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым", nameof(name));
        }

        if (weight <= 0)
        {
            throw new ArgumentOutOfRangeException("Вес должен быть положительным", nameof(weight));
        }
    }

    public static void ValidateWeightToAdd(int weightToAdd)
    {
        if (weightToAdd <= 0)
        {
            throw new ArgumentOutOfRangeException("Добавляемый вес должен быть положительным", nameof(weightToAdd));
        }
    }
}