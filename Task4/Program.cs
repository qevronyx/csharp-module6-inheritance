using System.Text;
using Task4;

Console.OutputEncoding = Encoding.UTF8;

List<Worker> workers =
[
    new President("Олена Коваленко", "ТехноСвіт"),
    new Security("Іван Мельник", "головний офіс"),
    new Manager("Марія Шевчук", 12),
    new Engineer("Андрій Бондар", "розробка програмного забезпечення")
];

foreach (Worker worker in workers)
    worker.Print();
