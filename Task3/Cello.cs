namespace Task3;

public class Cello : MusicalInstrument
{
    public Cello(string name, string description)
        : base(name, description)
    {
    }

    public override void Sound() => Console.WriteLine("Звук: Вум-м-м-м...");

    public override void Show() => Console.WriteLine($"Віолончель: {Name}");

    public override void Desc() => Console.WriteLine($"Опис (струнний смичковий інструмент): {Description}");

    public override void History() => Console.WriteLine(
        "Історія: з'явилася в XVI столітті на півночі Італії як басовий інструмент скрипкової родини.");
}
