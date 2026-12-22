namespace Task3;

public class Ukulele : MusicalInstrument
{
    public Ukulele(string name, string description)
        : base(name, description)
    {
    }

    public override void Sound() => Console.WriteLine("Звук: Трень-брень!");

    public override void Show() => Console.WriteLine($"Укулеле: {Name}");

    public override void Desc() => Console.WriteLine($"Опис (струнний щипковий інструмент): {Description}");

    public override void History() => Console.WriteLine(
        "Історія: виникло на Гаваях у 1880-х роках на основі маленьких гітар, які привезли переселенці з Мадейри.");
}
