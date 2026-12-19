using EquipmentRental.Bootstrap;
using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Rentals;
using EquipmentRental.Domain.Users;

namespace EquipmentRental.UI;

/// <summary>
/// Scenariusz demonstracyjny z treści zadania (kroki 1–7). Używa ManualClock,
/// żeby bez czekania pokazać zwrot w terminie i zwrot spóźniony.
/// </summary>
public sealed class DemoScenario
{
    private readonly AppServices _app;
    private readonly ManualClock _clock;
    private readonly ConsolePresenter _out;

    public DemoScenario(AppServices app, ManualClock clock, ConsolePresenter presenter)
    {
        _app = app;
        _clock = clock;
        _out = presenter;
    }

    public void Run()
    {
        _out.Header($"START DEMO – data systemowa: {ConsolePresenter.Date(_clock.Now)}");

        // 1. Sprzęt różnych typów
        _out.Header("1. Dodawanie sprzętu");
        var laptop1 = _app.Equipment.Add(new Laptop("ThinkPad T14", "Lenovo", 16, "Intel Core i5-1335U"));
        var laptop2 = _app.Equipment.Add(new Laptop("MacBook Air M2", "Apple", 8, "Apple M2"));
        var laptop3 = _app.Equipment.Add(new Laptop("Latitude 5440", "Dell", 16, "Intel Core i7-1365U"));
        var projector1 = _app.Equipment.Add(new Projector("EB-W51", "Epson", 4000, "1280x800"));
        var projector2 = _app.Equipment.Add(new Projector("MH560", "BenQ", 3800, "1920x1080"));
        var camera1 = _app.Equipment.Add(new Camera("Alpha a6400", "Sony", 24.2, true));
        var camera2 = _app.Equipment.Add(new Camera("PowerShot G7 X", "Canon", 20.1, false));
        _out.ShowEquipment(_app.Equipment.GetAll());

        // 2. Użytkownicy różnych typów
        _out.Header("2. Dodawanie użytkowników");
        var anna = _app.Users.Register(new Student("Anna", "Kowalska", "s27001"));
        var piotr = _app.Users.Register(new Student("Piotr", "Nowak", "s27002"));
        var ewa = _app.Users.Register(new Employee("Ewa", "Wiśniewska", "Katedra Baz Danych"));
        _out.ShowUsers(_app.Users.GetAll());

        // 3. Poprawne wypożyczenia
        _out.Header("3. Poprawne wypożyczenia");
        var annaLaptop = Rent(anna.Id, laptop1.Id, 7);
        var annaCamera = Rent(anna.Id, camera1.Id, 3);
        Rent(ewa.Id, projector1.Id, 14);
        Rent(piotr.Id, laptop2.Id, 5);

        // 4. Niepoprawne operacje
        _out.Header("4. Próby niepoprawnych operacji");
        _out.Show(_app.Equipment.MarkAsUnavailable(projector2.Id, "wymiana lampy"),
            $"{projector2.Name} oznaczony jako niedostępny (serwis).");

        _out.Info("a) wypożyczenie sprzętu niedostępnego:");
        Rent(ewa.Id, projector2.Id, 3);

        _out.Info("b) studentka Anna ma już 2 wypożyczenia – próba trzeciego:");
        Rent(anna.Id, laptop3.Id, 3);

        _out.Info("c) wypożyczenie sprzętu, który ktoś już ma:");
        Rent(ewa.Id, laptop1.Id, 3);

        _out.Info("d) oznaczenie wypożyczonego sprzętu jako niedostępny:");
        _out.Show(_app.Equipment.MarkAsUnavailable(laptop2.Id, "pęknięta matryca"), "oznaczono");

        _out.Info($"e) zbyt długi okres (limit {_app.Rules.MaxRentalDays} dni):");
        Rent(ewa.Id, camera2.Id, 60);

        // Aktywne wypożyczenia użytkownika
        _out.Header($"Aktywne wypożyczenia: {anna.FullName}");
        _out.ShowRentals(_app.Rentals.GetActiveRentalsOf(anna.Id).Value, _clock.Now);

        // 5. Zwrot w terminie
        _clock.Advance(TimeSpan.FromDays(2));
        _out.Header($"5. Zwrot w terminie – mijają 2 dni, jest {ConsolePresenter.Date(_clock.Now)}");
        Return(annaCamera!.Id);

        // Po zwrocie Anna znowu mieści się w limicie
        _out.Info("Anna ma teraz 1 aktywne wypożyczenie, więc może wypożyczyć kolejny laptop:");
        Rent(anna.Id, laptop3.Id, 3);

        // 6. Zwrot opóźniony
        _clock.Advance(TimeSpan.FromDays(8).Add(TimeSpan.FromHours(3)));
        _out.Header($"6. Zwrot po terminie – mija kolejne 8 dni i 3 h, jest {ConsolePresenter.Date(_clock.Now)}");
        _out.Info("Przeterminowane wypożyczenia przed zwrotem:");
        _out.ShowRentals(_app.Rentals.GetOverdueRentals(), _clock.Now);
        Console.WriteLine();
        Return(annaLaptop!.Id);

        // 7. Raport końcowy
        _out.ShowReport(_app.Reports.Generate());
    }

    private Rental? Rent(int userId, int equipmentId, int days)
    {
        var result = _app.Rentals.Rent(userId, equipmentId, days);
        if (result.IsSuccess)
        {
            var r = result.Value;
            _out.Success($"{r.User.FullName} wypożycza {r.Equipment.Name} na {days} dni " +
                         $"(zwrot do {ConsolePresenter.Date(r.DueDate)}), wypożyczenie #{r.Id}");
            return r;
        }

        _out.Error(result.Error);
        return null;
    }

    private void Return(int rentalId)
    {
        var result = _app.Rentals.Return(rentalId);
        if (result.IsFailure)
        {
            _out.Error(result.Error);
            return;
        }

        _out.Success($"Przyjęto zwrot wypożyczenia #{rentalId}.");
        _out.ShowRental(result.Value);
    }
}
