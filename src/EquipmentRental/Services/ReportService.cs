using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Rentals;
using EquipmentRental.Domain.Users;
using EquipmentRental.Persistence;

namespace EquipmentRental.Services;

public enum ReportFilter
{
    Full,
    AvailableEquipmentOnly,
    OverdueRentalsOnly
}

public sealed record CategorySummary(string Category, int Total, int Available, int Rented, int Unavailable);

/// <summary>Dane raportu – bez formatowania. O wyglądzie decyduje warstwa konsolowa.</summary>
public sealed record RentalReport(
    DateTime GeneratedAt,
    ReportFilter Filter,
    int UsersCount,
    int EquipmentCount,
    int AvailableCount,
    int RentedCount,
    int UnavailableCount,
    int ActiveRentalsCount,
    int OverdueRentalsCount,
    int CompletedRentalsCount,
    int LateReturnsCount,
    decimal TotalPenalties,
    IReadOnlyList<CategorySummary> Categories,
    IReadOnlyList<Equipment> EquipmentDetails,
    IReadOnlyList<Rental> RentalDetails);

public sealed class ReportService
{
    private readonly IRepository<Equipment> _equipment;
    private readonly IRepository<Rental> _rentals;
    private readonly IRepository<User> _users;
    private readonly IClock _clock;

    public ReportService(
        IRepository<Equipment> equipment,
        IRepository<Rental> rentals,
        IRepository<User> users,
        IClock clock)
    {
        _equipment = equipment;
        _rentals = rentals;
        _users = users;
        _clock = clock;
    }

    public RentalReport Generate(ReportFilter filter = ReportFilter.Full)
    {
        var now = _clock.Now;
        var equipment = _equipment.GetAll();
        var rentals = _rentals.GetAll();
        var completed = rentals.Where(r => !r.IsActive).ToList();
        var overdue = rentals.Where(r => r.IsOverdue(now)).OrderBy(r => r.DueDate).ToList();

        var categories = equipment
            .GroupBy(e => e.Category)
            .Select(g => new CategorySummary(
                g.Key,
                g.Count(),
                g.Count(e => e.Status == EquipmentStatus.Available),
                g.Count(e => e.Status == EquipmentStatus.Rented),
                g.Count(e => e.Status == EquipmentStatus.Unavailable)))
            .OrderBy(c => c.Category)
            .ToList();

        IReadOnlyList<Equipment> equipmentDetails = filter switch
        {
            ReportFilter.Full => equipment,
            ReportFilter.AvailableEquipmentOnly => equipment.Where(e => e.IsAvailable).ToList(),
            _ => Array.Empty<Equipment>()
        };

        IReadOnlyList<Rental> rentalDetails = filter switch
        {
            ReportFilter.Full => rentals.Where(r => r.IsActive).ToList(),
            ReportFilter.OverdueRentalsOnly => overdue,
            _ => Array.Empty<Rental>()
        };

        return new RentalReport(
            GeneratedAt: now,
            Filter: filter,
            UsersCount: _users.GetAll().Count,
            EquipmentCount: equipment.Count,
            AvailableCount: equipment.Count(e => e.Status == EquipmentStatus.Available),
            RentedCount: equipment.Count(e => e.Status == EquipmentStatus.Rented),
            UnavailableCount: equipment.Count(e => e.Status == EquipmentStatus.Unavailable),
            ActiveRentalsCount: rentals.Count(r => r.IsActive),
            OverdueRentalsCount: overdue.Count,
            CompletedRentalsCount: completed.Count,
            LateReturnsCount: completed.Count(r => r.WasReturnedOnTime == false),
            TotalPenalties: completed.Sum(r => r.Penalty),
            Categories: categories,
            EquipmentDetails: equipmentDetails,
            RentalDetails: rentalDetails);
    }
}
