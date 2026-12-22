namespace Task3;

public class MusicalInstrument
{
    public MusicalInstrument(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }
    public string Description { get; }

    public virtual void Sound() => Console.WriteLine("Звук: невідомий");

    public virtual void Show() => Console.WriteLine($"Інструмент: {Name}");

    public virtual void Desc() => Console.WriteLine($"Опис: {Description}");

    public virtual void History() => Console.WriteLine("Історія: невідома");
}
