namespace EquipmentRental.Domain.Inventory;

/// <summary>
/// Część wspólna każdego egzemplarza sprzętu. Klasa pilnuje własnych niezmienników
/// (poprawne przejścia między statusami), ale nie zna reguł biznesowych wypożyczalni
/// (limity, kary) – te są w warstwie polityk i serwisów.
/// </summary>
public abstract class Equipment : Entity
{
    protected Equipment(string name, string manufacturer)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa sprzętu nie może być pusta.", nameof(name));
        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Producent nie może być pusty.", nameof(manufacturer));

        Name = name.Trim();
        Manufacturer = manufacturer.Trim();
    }

    public string Name { get; }
    public string Manufacturer { get; }
    public EquipmentStatus Status { get; private set; } = EquipmentStatus.Available;
    public string? UnavailabilityReason { get; private set; }

    public bool IsAvailable => Status == EquipmentStatus.Available;

    /// <summary>Nazwa kategorii wyświetlana w raportach.</summary>
    public abstract string Category { get; }

    /// <summary>Opis pól specyficznych dla danego typu sprzętu.</summary>
    public abstract string SpecificDetails { get; }

    public void MarkAsRented()
    {
        if (Status != EquipmentStatus.Available)
            throw new InvalidOperationException($"Nie można wypożyczyć sprzętu o statusie {Status}.");
        Status = EquipmentStatus.Rented;
    }

    public void MarkAsReturned()
    {
        if (Status != EquipmentStatus.Rented)
            throw new InvalidOperationException("Zwrócić można tylko wypożyczony sprzęt.");
        Status = EquipmentStatus.Available;
    }

    public void MarkAsUnavailable(string reason)
    {
        if (Status == EquipmentStatus.Rented)
            throw new InvalidOperationException("Sprzęt jest wypożyczony – najpierw musi zostać zwrócony.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Podaj powód niedostępności.", nameof(reason));

        Status = EquipmentStatus.Unavailable;
        UnavailabilityReason = reason.Trim();
    }

    public void MarkAsAvailable()
    {
        if (Status != EquipmentStatus.Unavailable)
            throw new InvalidOperationException("Przywrócić można tylko sprzęt oznaczony jako niedostępny.");

        Status = EquipmentStatus.Available;
        UnavailabilityReason = null;
    }

    public override string ToString() => $"#{Id} {Category} \"{Name}\" ({Manufacturer})";
}
