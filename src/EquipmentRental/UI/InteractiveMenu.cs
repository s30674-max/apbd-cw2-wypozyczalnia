using EquipmentRental.Bootstrap;
using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Users;
using EquipmentRental.Services;

namespace EquipmentRental.UI;

/// <summary>
/// Interaktywne menu tekstowe. Tylko zbiera dane od użytkownika i woła serwisy –
/// nie podejmuje żadnych decyzji biznesowych.
/// </summary>
public sealed class InteractiveMenu
{
    private readonly AppServices _app;
    private readonly IClock _clock;
    private readonly ConsolePresenter _out;
    private readonly IReadOnlyList<(string Label, Action Action)> _items;

    public InteractiveMenu(AppServices app, IClock clock, ConsolePresenter presenter)
    {
        _app = app;
        _clock = clock;
        _out = presenter;
        _items = new List<(string, Action)>
        {
            ("Dodaj użytkownika", AddUser),
            ("Dodaj sprzęt", AddEquipment),
            ("Lista całego sprzętu", () => _out.ShowEquipment(_app.Equipment.GetAll())),
            ("Lista dostępnego sprzętu", () => _out.ShowEquipment(_app.Equipment.GetAvailable())),
            ("Wypożycz sprzęt", Rent),
            ("Przyjmij zwrot", Return),
            ("Oznacz sprzęt jako niedostępny", MarkUnavailable),
            ("Przywróć sprzęt do użytku", MarkAvailable),
            ("Aktywne wypożyczenia użytkownika", ShowUserRentals),
            ("Przeterminowane wypożyczenia", () => _out.ShowRentals(_app.Rentals.GetOverdueRentals(), _clock.Now)),
            ("Raport", ShowReport),
            ("Lista użytkowników", () => _out.ShowUsers(_app.Users.GetAll()))
        };
    }

    public void Run()
    {
        while (true)
        {
            _out.Header("WYPOŻYCZALNIA SPRZĘTU – MENU");
            for (var i = 0; i < _items.Count; i++)
                _out.Info($"{i + 1,2}. {_items[i].Label}");
            _out.Info(" 0. Wyjście");

            int choice;
            try
            {
                choice = ConsoleInput.ReadInt("Wybór", 0, _items.Count);
            }
            catch (EndOfStreamException)
            {
                return;
            }

            if (choice == 0) return;

            try
            {
                _items[choice - 1].Action();
            }
            catch (ArgumentException ex)
            {
                // Konstruktory domenowe zgłaszają ArgumentException przy błędnych danych.
                _out.Error(ex.Message);
            }
            catch (EndOfStreamException)
            {
                return;
            }
        }
    }

    private void AddUser()
    {
        var isStudent = ConsoleInput.ReadInt("Typ (1 – student, 2 – pracownik)", 1, 2) == 1;
        var firstName = ConsoleInput.ReadText("Imię");
        var lastName = ConsoleInput.ReadText("Nazwisko");

        User user = isStudent
            ? new Student(firstName, lastName, ConsoleInput.ReadText("Numer indeksu"))
            : new Employee(firstName, lastName, ConsoleInput.ReadText("Jednostka"));

        _app.Users.Register(user);
        _out.Success($"Dodano użytkownika {user}.");
    }

    private void AddEquipment()
    {
        var type = ConsoleInput.ReadInt("Typ (1 – laptop, 2 – projektor, 3 – aparat)", 1, 3);
        var name = ConsoleInput.ReadText("Nazwa / model");
        var manufacturer = ConsoleInput.ReadText("Producent");

        Equipment equipment = type switch
        {
            1 => new Laptop(name, manufacturer,
                ConsoleInput.ReadInt("RAM [GB]", 1, 1024),
                ConsoleInput.ReadText("Procesor")),
            2 => new Projector(name, manufacturer,
                ConsoleInput.ReadInt("Jasność [lm]", 1, 100_000),
                ConsoleInput.ReadText("Rozdzielczość")),
            _ => new Camera(name, manufacturer,
                ConsoleInput.ReadDouble("Matryca [Mpx]"),
                ConsoleInput.ReadYesNo("Wymienna optyka"))
        };

        _app.Equipment.Add(equipment);
        _out.Success($"Dodano {equipment}.");
    }

    private void Rent()
    {
        var userId = ConsoleInput.ReadInt("Id użytkownika", 1);
        var equipmentId = ConsoleInput.ReadInt("Id sprzętu", 1);
        var days = ConsoleInput.ReadInt("Na ile dni", 1);

        var result = _app.Rentals.Rent(userId, equipmentId, days);
        if (result.IsFailure) { _out.Error(result.Error); return; }

        _out.Success("Wypożyczono.");
        _out.ShowRental(result.Value);
    }

    private void Return()
    {
        _out.ShowRentals(_app.Rentals.GetActiveRentals(), _clock.Now);
        var rentalId = ConsoleInput.ReadInt("Id wypożyczenia", 1);

        var result = _app.Rentals.Return(rentalId);
        if (result.IsFailure) { _out.Error(result.Error); return; }

        _out.Success("Przyjęto zwrot.");
        _out.ShowRental(result.Value);
    }

    private void MarkUnavailable()
    {
        var id = ConsoleInput.ReadInt("Id sprzętu", 1);
        var reason = ConsoleInput.ReadText("Powód (np. uszkodzenie, serwis)");
        _out.Show(_app.Equipment.MarkAsUnavailable(id, reason), "Sprzęt oznaczony jako niedostępny.");
    }

    private void MarkAvailable()
    {
        var id = ConsoleInput.ReadInt("Id sprzętu", 1);
        _out.Show(_app.Equipment.MarkAsAvailable(id), "Sprzęt znowu dostępny.");
    }

    private void ShowUserRentals()
    {
        var id = ConsoleInput.ReadInt("Id użytkownika", 1);
        var result = _app.Rentals.GetActiveRentalsOf(id);
        if (result.IsFailure) { _out.Error(result.Error); return; }
        _out.ShowRentals(result.Value, _clock.Now);
    }

    private void ShowReport()
    {
        var filter = ConsoleInput.ReadInt("Zakres (1 – pełny, 2 – tylko dostępny sprzęt, 3 – tylko przeterminowane)", 1, 3) switch
        {
            2 => ReportFilter.AvailableEquipmentOnly,
            3 => ReportFilter.OverdueRentalsOnly,
            _ => ReportFilter.Full
        };
        _out.ShowReport(_app.Reports.Generate(filter));
    }
}
