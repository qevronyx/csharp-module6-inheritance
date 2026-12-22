namespace Task2;

public class Microwave : Device
{
    public Microwave(string name, string description, int powerWatts)
        : base(name, description)
    {
        PowerWatts = powerWatts;
    }

    public int PowerWatts { get; }

    public override void Sound() => Console.WriteLine("Звук: Ж-ж-ж... дзинь!");

    public override void Show() => Console.WriteLine($"Мікрохвильовка: {Name}");

    public override void Desc()
    {
        base.Desc();
        Console.WriteLine($"Потужність: {PowerWatts} Вт");
    }
}
