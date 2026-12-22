namespace Task4;

public abstract class Worker
{
    protected Worker(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public abstract void Print();
}
