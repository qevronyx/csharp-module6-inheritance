namespace Task6;

public class Furniture : Product
{
    public Furniture(string name, decimal price)
        : base(name, price)
    {
    }

    public override decimal CalculateDiscount() =>
        Math.Min(Price * 0.15m, 3_000m);
}
