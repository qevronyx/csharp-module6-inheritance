namespace Task5;

public class Course
{
    public Course(string name, int duration)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(duration);
        Name = name;
        Duration = duration;
    }

    public string Name { get; }

    public int Duration { get; }

    public override string ToString() => $"Курс: {Name}, тривалість: {Duration} год";
}
