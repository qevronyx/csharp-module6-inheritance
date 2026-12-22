namespace Task4;

public class Engineer : Worker
{
    public Engineer(string name, string specialization)
        : base(name)
    {
        Specialization = specialization;
    }

    public string Specialization { get; }

    public override void Print() =>
        Console.WriteLine($"Інженер {Name}. Спеціалізація: {Specialization}.");
}
