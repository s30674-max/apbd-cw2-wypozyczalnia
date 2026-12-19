using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Rentals;
using EquipmentRental.Domain.Users;
using EquipmentRental.Persistence;
using EquipmentRental.Policies;
using EquipmentRental.Services;

namespace EquipmentRental.Bootstrap;

/// <summary>Zestaw serwisów, z których korzysta warstwa konsolowa.</summary>
public sealed record AppServices(
    UserService Users,
    EquipmentService Equipment,
    RentalService Rentals,
    ReportService Reports,
    RentalRules Rules);

/// <summary>
/// Composition root – jedyne miejsce, które wie, jakie konkretne implementacje
/// (repozytoria w pamięci, polityki) są ze sobą łączone.
/// </summary>
public static class AppComposition
{
    public static AppServices Create(IClock clock, RentalRules? rules = null)
    {
        rules ??= RentalRules.Default;

        var users = new InMemoryRepository<User>();
        var equipment = new InMemoryRepository<Equipment>();
        var rentals = new InMemoryRepository<Rental>();

        var rentalService = new RentalService(
            rentals, users, equipment,
            new UserTypeRentalLimitPolicy(rules),
            new DailyLateFeePolicy(rules),
            clock,
            rules);

        return new AppServices(
            new UserService(users),
            new EquipmentService(equipment),
            rentalService,
            new ReportService(equipment, rentals, users, clock),
            rules);
    }
}
