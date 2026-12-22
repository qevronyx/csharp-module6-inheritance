namespace Task2;

public class Device
{
    public Device(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }
    public string Description { get; }

    public virtual void Sound() => Console.WriteLine("Звук: невідомий");

    public virtual void Show() => Console.WriteLine($"Пристрій: {Name}");

    public virtual void Desc() => Console.WriteLine($"Опис: {Description}");
}
