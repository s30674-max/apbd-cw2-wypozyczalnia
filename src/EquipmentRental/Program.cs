using EquipmentRental.Bootstrap;
using EquipmentRental.Common;
using EquipmentRental.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var clock = new ManualClock(new DateTime(2026, 3, 2, 10, 0, 0));
var app = AppComposition.Create(clock);
new DemoScenario(app, clock, new ConsolePresenter()).Run();
