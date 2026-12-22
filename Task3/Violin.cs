namespace Task3;

public class Violin : MusicalInstrument
{
    public Violin(string name, string description)
        : base(name, description)
    {
    }

    public override void Sound() => Console.WriteLine("Звук: Ті-лі-лі-і-і!");

    public override void Show() => Console.WriteLine($"Скрипка: {Name}");

    public override void Desc() => Console.WriteLine($"Опис (струнний смичковий інструмент): {Description}");

    public override void History() => Console.WriteLine(
        "Історія: сучасна форма склалася в XVI столітті на півночі Італії; одним із перших майстрів був Андреа Аматі з Кремони.");
}
