namespace Task4;

public class President : Worker
{
    public President(string name, string company)
        : base(name)
    {
        Company = company;
    }

    public string Company { get; }

    public override void Print() =>
        Console.WriteLine($"Президент {Name}. Керує компанією: {Company}.");
}
