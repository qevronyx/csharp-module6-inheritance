namespace Task6;

public class Electronics : Product
{
    public Electronics(string name, decimal price)
        : base(name, price)
    {
    }

    public override decimal CalculateDiscount() =>
        Price >= 20_000m ? Price * 0.10m : Price * 0.05m;
}
