namespace Task4;

public class Security : Worker
{
    public Security(string name, string guardedObject)
        : base(name)
    {
        GuardedObject = guardedObject;
    }

    public string GuardedObject { get; }

    public override void Print() =>
        Console.WriteLine($"Охоронець {Name}. Охороняє об'єкт: {GuardedObject}.");
}
