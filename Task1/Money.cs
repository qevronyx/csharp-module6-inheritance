namespace Task1;

public class Money
{
    private int _whole;
    private int _coins;

    public Money(int whole, int coins, string currency = "грн")
    {
        SetValue(whole, coins);
        Currency = currency;
    }

    public string Currency { get; }

    public int Whole
    {
        get => _whole;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _whole = value;
        }
    }

    public int Coins
    {
        get => _coins;
        set
        {
            if (value is < 0 or > 99)
                throw new ArgumentOutOfRangeException(nameof(value), "Копійки мають бути в межах від 0 до 99.");
            _coins = value;
        }
    }

    public void SetValue(int whole, int coins)
    {
        Whole = whole;
        Coins = coins;
    }

    public void Print() => Console.WriteLine(this);

    public override string ToString() => $"{Whole},{Coins:00} {Currency}";
}
