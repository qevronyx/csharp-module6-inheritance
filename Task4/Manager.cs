namespace Task4;

public class Manager : Worker
{
    public Manager(string name, int teamSize)
        : base(name)
    {
        TeamSize = teamSize;
    }

    public int TeamSize { get; }

    public override void Print() =>
        Console.WriteLine($"Менеджер {Name}. Кількість підлеглих: {TeamSize}.");
}
