namespace Task2;

public class Steamship : Device
{
    public Steamship(string name, string description, int passengerCapacity)
        : base(name, description)
    {
        PassengerCapacity = passengerCapacity;
    }

    public int PassengerCapacity { get; }

    public override void Sound() => Console.WriteLine("Звук: Ту-ту-у-у!");

    public override void Show() => Console.WriteLine($"Пароплав: {Name}");

    public override void Desc()
    {
        base.Desc();
        Console.WriteLine($"Місткість: {PassengerCapacity} пасажирів");
    }
}
