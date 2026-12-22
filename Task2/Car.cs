namespace Task2;

public class Car : Device
{
    public Car(string name, string description, int maxSpeedKmh)
        : base(name, description)
    {
        MaxSpeedKmh = maxSpeedKmh;
    }

    public int MaxSpeedKmh { get; }

    public override void Sound() => Console.WriteLine("Звук: Вр-р-рум! Бі-біп!");

    public override void Show() => Console.WriteLine($"Автомобіль: {Name}");

    public override void Desc()
    {
        base.Desc();
        Console.WriteLine($"Максимальна швидкість: {MaxSpeedKmh} км/год");
    }
}
