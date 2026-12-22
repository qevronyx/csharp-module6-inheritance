namespace Task1;

public class Product : Money
{
    public Product(string name, int whole, int coins, string currency = "грн")
        : base(whole, coins, currency)
    {
        Name = name;
    }

    public string Name { get; }

    public void ReducePrice(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        decimal newPrice = Whole + Coins / 100m - Math.Round(amount, 2);
        if (newPrice < 0)
            throw new InvalidOperationException("Не можна зменшити ціну більше, ніж на її поточне значення.");

        int whole = (int)newPrice;
        SetValue(whole, (int)((newPrice - whole) * 100));
    }

    public override string ToString() => $"{Name}: {base.ToString()}";
}
