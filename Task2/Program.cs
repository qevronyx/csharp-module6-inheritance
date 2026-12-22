using System.Text;
using Task2;

Console.OutputEncoding = Encoding.UTF8;

List<Device> devices =
[
    new Kettle("Kitchen Mini", "електричний чайник з автоматичним вимкненням", 1.7),
    new Microwave("Heat Pro", "мікрохвильова піч із грилем", 800),
    new Car("City Drive", "п'ятимісний міський автомобіль", 190),
    new Steamship("Дніпро", "річковий пароплав для прогулянок", 250)
];

foreach (Device device in devices)
{
    device.Show();
    device.Desc();
    device.Sound();
    Console.WriteLine();
}
