using System.Text;
using Task6;

Console.OutputEncoding = Encoding.UTF8;

List<Product> products =
[
    new Electronics("Ноутбук", 32_000m),
    new Electronics("Навушники", 2_500m),
    new Furniture("Стілець", 1_800m),
    new Furniture("Диван", 24_000m)
];

foreach (Product product in products)
{
    decimal discount = product.CalculateDiscount();
    Console.WriteLine(
        $"{product.Name}: ціна {product.Price:F2} грн, знижка {discount:F2} грн, до сплати {product.Price - discount:F2} грн");
}
