using EquipmentRental.Bootstrap;
using EquipmentRental.Common;
using EquipmentRental.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var presenter = new ConsolePresenter();

if (args.Contains("--menu"))
{
    // Tryb interaktywny: prawdziwy zegar systemowy + kilka przykładowych rekordów.
    var clock = new SystemClock();
    var app = AppComposition.Create(clock);
    SampleData.Seed(app);
    new InteractiveMenu(app, clock, presenter).Run();
}
else
{
    // Domyślnie: scenariusz demonstracyjny z treści zadania, z "przewijanym" zegarem.
    var clock = new ManualClock(new DateTime(2026, 3, 2, 10, 0, 0));
    var app = AppComposition.Create(clock);
    new DemoScenario(app, clock, presenter).Run();
}
