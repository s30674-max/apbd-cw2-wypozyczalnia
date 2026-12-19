using EquipmentRental.Domain.Users;

namespace EquipmentRental.Policies;

/// <summary>
/// JEDNO miejsce z wartościami reguł biznesowych. Chcesz zmienić limit studenta
/// albo stawkę kary – zmieniasz tylko tutaj (albo podajesz inną instancję w Program.cs).
/// </summary>
public sealed record RentalRules
{
    public required IReadOnlyDictionary<UserType, int> MaxActiveRentals { get; init; }

    /// <summary>Kara za każdy rozpoczęty dzień opóźnienia.</summary>
    public required decimal LateFeePerDay { get; init; }

    /// <summary>Górny limit kary za jedno wypożyczenie.</summary>
    public required decimal MaxLateFee { get; init; }

    /// <summary>Maksymalny okres jednego wypożyczenia w dniach.</summary>
    public required int MaxRentalDays { get; init; }

    public static RentalRules Default { get; } = new()
    {
        MaxActiveRentals = new Dictionary<UserType, int>
        {
            [UserType.Student] = 2,
            [UserType.Employee] = 5
        },
        LateFeePerDay = 10m,
        MaxLateFee = 300m,
        MaxRentalDays = 30
    };
}
