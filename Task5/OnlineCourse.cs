namespace Task5;

public class OnlineCourse : Course
{
    public OnlineCourse(string name, int duration, string platform)
        : base(name, duration)
    {
        Platform = platform;
    }

    public string Platform { get; }

    public override string ToString() => $"{base.ToString()}, платформа: {Platform}";
}
