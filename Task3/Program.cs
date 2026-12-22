using System.Text;
using Task3;

Console.OutputEncoding = Encoding.UTF8;

List<MusicalInstrument> instruments =
[
    new Violin("Концертна скрипка", "4 струни, розмір 4/4"),
    new Trombone("Теноровий тромбон", "куліса для зміни висоти звуку, стрій сі-бемоль"),
    new Ukulele("Сопранове укулеле", "4 струни, стрій G-C-E-A"),
    new Cello("Оркестрова віолончель", "4 струни, грають сидячи, розмір 4/4")
];

foreach (MusicalInstrument instrument in instruments)
{
    instrument.Show();
    instrument.Desc();
    instrument.Sound();
    instrument.History();
    Console.WriteLine();
}
