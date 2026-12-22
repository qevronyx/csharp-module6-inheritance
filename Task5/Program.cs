using System.Text;
using Task5;

Console.OutputEncoding = Encoding.UTF8;

Course course = new("Основи алгоритмів", 40);
OnlineCourse onlineCourse = new("C# для початківців", 60, "Coursera");

Console.WriteLine(course);
Console.WriteLine(onlineCourse);
