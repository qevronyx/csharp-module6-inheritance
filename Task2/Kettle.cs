namespace Task2;

public class Kettle : Device
{
    public Kettle(string name, string description, double volumeLiters)
        : base(name, description)
    {
        VolumeLiters = volumeLiters;
    }

    public double VolumeLiters { get; }

    public override void Sound() => Console.WriteLine("Звук: Ш-ш-ш... клац!");

    public override void Show() => Console.WriteLine($"Чайник: {Name}");

    public override void Desc()
    {
        base.Desc();
        Console.WriteLine($"Об'єм: {VolumeLiters} л");
    }
}
