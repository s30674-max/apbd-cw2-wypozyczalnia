using EquipmentRental.Bootstrap;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Users;

namespace EquipmentRental.UI;

/// <summary>Przykładowe dane startowe dla trybu interaktywnego.</summary>
public static class SampleData
{
    public static void Seed(AppServices app)
    {
        app.Equipment.Add(new Laptop("ThinkPad T14", "Lenovo", 16, "Intel Core i5-1335U"));
        app.Equipment.Add(new Laptop("MacBook Air M2", "Apple", 8, "Apple M2"));
        app.Equipment.Add(new Projector("EB-W51", "Epson", 4000, "1280x800"));
        app.Equipment.Add(new Camera("Alpha a6400", "Sony", 24.2, true));

        app.Users.Register(new Student("Anna", "Kowalska", "s27001"));
        app.Users.Register(new Employee("Ewa", "Wiśniewska", "Katedra Baz Danych"));
    }
}
