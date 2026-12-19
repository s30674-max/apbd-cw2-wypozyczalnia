using System.Globalization;
using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Rentals;
using EquipmentRental.Domain.Users;
using EquipmentRental.Services;

namespace EquipmentRental.UI;

/// <summary>
/// Cała wiedza o tym, JAK wypisać dane na konsolę. Serwisy zwracają obiekty,
/// presenter je formatuje – dzięki temu logika nie zależy od Console.
/// </summary>
public sealed class ConsolePresenter
{
    private static readonly CultureInfo Pl = CultureInfo.GetCultureInfo("pl-PL");

    public void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine($" {title}");
        Console.WriteLine(new string('=', 70));
    }

    public void Info(string message) => Console.WriteLine($"  {message}");

    public void Success(string message) => WriteColored($"  [OK] {message}", ConsoleColor.Green);

    public void Error(string message) => WriteColored($"  [BŁĄD] {message}", ConsoleColor.Red);

    public void Show(Result result, string successMessage)
    {
        if (result.IsSuccess) Success(successMessage);
        else Error(result.Error);
    }

    public void ShowUsers(IReadOnlyList<User> users)
    {
        if (users.Count == 0) { Info("(brak użytkowników)"); return; }
        foreach (var u in users)
            Info($"#{u.Id,-3} {u.FullName,-25} {TypeLabel(u.Type),-10} {UserExtra(u)}");
    }

    public void ShowEquipment(IReadOnlyList<Equipment> items)
    {
        if (items.Count == 0) { Info("(brak sprzętu)"); return; }
        foreach (var e in items)
        {
            var status = StatusLabel(e);
            Info($"#{e.Id,-3} {e.Category,-10} {e.Name,-24} {status}");
            Info($"     {e.Manufacturer}; {e.SpecificDetails}");
        }
    }

    public void ShowRentals(IReadOnlyList<Rental> rentals, DateTime now)
    {
        if (rentals.Count == 0) { Info("(brak wypożyczeń)"); return; }
        foreach (var r in rentals)
        {
            var state = r.IsActive
                ? (r.IsOverdue(now) ? "PRZETERMINOWANE" : "aktywne")
                : (r.WasReturnedOnTime == true ? "zwrócone w terminie" : $"zwrócone po terminie, kara {Money(r.Penalty)}");
            Info($"#{r.Id,-3} {r.Equipment.Name,-24} -> {r.User.FullName,-22} " +
                 $"od {Date(r.RentedAt)} do {Date(r.DueDate)} [{state}]");
        }
    }

    public void ShowRental(Rental r)
    {
        Info($"Wypożyczenie #{r.Id}: {r.Equipment.Name} dla {r.User.FullName}");
        Info($"  wypożyczono: {Date(r.RentedAt)}, termin zwrotu: {Date(r.DueDate)} ({r.RentalDays} dni)");
        if (r.ReturnedAt is { } returned)
        {
            Info($"  zwrócono:    {Date(returned)} – {(r.WasReturnedOnTime == true ? "w terminie" : "PO TERMINIE")}");
            Info($"  kara:        {Money(r.Penalty)}");
        }
    }

    public void ShowReport(RentalReport report)
    {
        Header($"RAPORT STANU WYPOŻYCZALNI – {Date(report.GeneratedAt)} ({FilterLabel(report.Filter)})");
        Info($"Użytkownicy:              {report.UsersCount}");
        Info($"Sprzęt łącznie:           {report.EquipmentCount} " +
             $"(dostępny: {report.AvailableCount}, wypożyczony: {report.RentedCount}, niedostępny: {report.UnavailableCount})");
        Info($"Aktywne wypożyczenia:     {report.ActiveRentalsCount} (w tym przeterminowane: {report.OverdueRentalsCount})");
        Info($"Zakończone wypożyczenia:  {report.CompletedRentalsCount} (po terminie: {report.LateReturnsCount})");
        Info($"Naliczone kary łącznie:   {Money(report.TotalPenalties)}");

        Console.WriteLine();
        Info("Kategoria   razem  dostępne  wypożyczone  niedostępne");
        foreach (var c in report.Categories)
            Info($"{c.Category,-11} {c.Total,5}  {c.Available,8}  {c.Rented,11}  {c.Unavailable,11}");

        if (report.Filter != ReportFilter.OverdueRentalsOnly)
        {
            Console.WriteLine();
            Info(report.Filter == ReportFilter.AvailableEquipmentOnly ? "Sprzęt dostępny:" : "Sprzęt:");
            ShowEquipment(report.EquipmentDetails);
        }

        if (report.Filter != ReportFilter.AvailableEquipmentOnly)
        {
            Console.WriteLine();
            Info(report.Filter == ReportFilter.OverdueRentalsOnly ? "Przeterminowane wypożyczenia:" : "Aktywne wypożyczenia:");
            ShowRentals(report.RentalDetails, report.GeneratedAt);
        }
    }

    public static string Date(DateTime d) => d.ToString("yyyy-MM-dd HH:mm", Pl);
    public static string Money(decimal amount) => amount.ToString("0.00", Pl) + " zł";

    private static string StatusLabel(Equipment e) => e.Status switch
    {
        EquipmentStatus.Available => "dostępny",
        EquipmentStatus.Rented => "wypożyczony",
        EquipmentStatus.Unavailable => $"niedostępny: {e.UnavailabilityReason}",
        _ => e.Status.ToString()
    };

    private static string TypeLabel(UserType type) => type switch
    {
        UserType.Student => "student",
        UserType.Employee => "pracownik",
        _ => type.ToString()
    };

    private static string UserExtra(User u) => u switch
    {
        Student s => $"indeks: {s.StudentNumber}",
        Employee e => $"jednostka: {e.Department}",
        _ => string.Empty
    };

    private static string FilterLabel(ReportFilter f) => f switch
    {
        ReportFilter.AvailableEquipmentOnly => "tylko dostępny sprzęt",
        ReportFilter.OverdueRentalsOnly => "tylko przeterminowane",
        _ => "pełny"
    };

    private static void WriteColored(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
