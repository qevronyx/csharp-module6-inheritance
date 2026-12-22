using System.Text;
using Task1;

Console.OutputEncoding = Encoding.UTF8;

Money money = new(100, 5);
Console.Write("Сума: ");
money.Print();

money.SetValue(250, 50);
Console.Write("Після зміни: ");
money.Print();

Product product = new("Навушники", 1200, 25);
product.Print();

product.ReducePrice(150.75m);
Console.Write("Після зменшення ціни на 150,75 — ");
product.Print();

try
{
    product.ReducePrice(5000);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}
