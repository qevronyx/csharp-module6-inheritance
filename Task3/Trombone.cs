namespace Task3;

public class Trombone : MusicalInstrument
{
    public Trombone(string name, string description)
        : base(name, description)
    {
    }

    public override void Sound() => Console.WriteLine("Звук: Ту-ду-у-ум!");

    public override void Show() => Console.WriteLine($"Тромбон: {Name}");

    public override void Desc() => Console.WriteLine($"Опис (мідний духовий інструмент): {Description}");

    public override void History() => Console.WriteLine(
        "Історія: з'явився в Європі у XV столітті; його ранній різновид відомий як сакбут.");
}
