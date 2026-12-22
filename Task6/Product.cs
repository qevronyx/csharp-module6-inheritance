namespace Task6;

public abstract class Product
{
    protected Product(string name, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        Name = name;
        Price = price;
    }

    public string Name { get; }
    public decimal Price { get; }

    public abstract decimal CalculateDiscount();
}
