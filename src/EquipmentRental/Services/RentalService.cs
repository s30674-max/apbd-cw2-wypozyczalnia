using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Rentals;
using EquipmentRental.Domain.Users;
using EquipmentRental.Persistence;
using EquipmentRental.Policies;

namespace EquipmentRental.Services;

/// <summary>
/// Proces wypożyczania i zwrotów. Serwis koordynuje: sprawdza warunki, pyta polityki
/// o limit i karę, zmienia stan obiektów domenowych. Same wartości reguł zna tylko RentalRules.
/// </summary>
public sealed class RentalService
{
    private readonly IRepository<Rental> _rentals;
    private readonly IRepository<User> _users;
    private readonly IRepository<Equipment> _equipment;
    private readonly IRentalLimitPolicy _limitPolicy;
    private readonly IPenaltyPolicy _penaltyPolicy;
    private readonly IClock _clock;
    private readonly int _maxRentalDays;

    public RentalService(
        IRepository<Rental> rentals,
        IRepository<User> users,
        IRepository<Equipment> equipment,
        IRentalLimitPolicy limitPolicy,
        IPenaltyPolicy penaltyPolicy,
        IClock clock,
        RentalRules rules)
    {
        _rentals = rentals;
        _users = users;
        _equipment = equipment;
        _limitPolicy = limitPolicy;
        _penaltyPolicy = penaltyPolicy;
        _clock = clock;
        _maxRentalDays = rules.MaxRentalDays;
    }

    public Result<Rental> Rent(int userId, int equipmentId, int days)
    {
        var user = _users.GetById(userId);
        if (user is null)
            return Result.Failure<Rental>($"Nie znaleziono użytkownika o id {userId}.");

        var equipment = _equipment.GetById(equipmentId);
        if (equipment is null)
            return Result.Failure<Rental>($"Nie znaleziono sprzętu o id {equipmentId}.");

        if (days <= 0 || days > _maxRentalDays)
            return Result.Failure<Rental>($"Okres wypożyczenia musi wynosić od 1 do {_maxRentalDays} dni.");

        switch (equipment.Status)
        {
            case EquipmentStatus.Unavailable:
                return Result.Failure<Rental>(
                    $"{equipment.Name} jest niedostępny ({equipment.UnavailabilityReason}).");
            case EquipmentStatus.Rented:
                return Result.Failure<Rental>($"{equipment.Name} jest już wypożyczony.");
        }

        var limit = _limitPolicy.GetMaxActiveRentals(user);
        var activeCount = CountActiveRentals(user.Id);
        if (activeCount >= limit)
            return Result.Failure<Rental>(
                $"{user.FullName} ({user.Type}) ma już {activeCount} aktywne wypożyczenia – limit to {limit}.");

        var rental = new Rental(user, equipment, _clock.Now, days);
        equipment.MarkAsRented();
        _rentals.Add(rental);
        return Result.Success(rental);
    }

    public Result<Rental> Return(int rentalId)
    {
        var rental = _rentals.GetById(rentalId);
        if (rental is null)
            return Result.Failure<Rental>($"Nie znaleziono wypożyczenia o id {rentalId}.");
        if (!rental.IsActive)
            return Result.Failure<Rental>($"Wypożyczenie #{rentalId} zostało już rozliczone.");

        var now = _clock.Now;
        var penalty = _penaltyPolicy.CalculatePenalty(rental, now);
        rental.CompleteReturn(now, penalty);
        rental.Equipment.MarkAsReturned();
        return Result.Success(rental);
    }

    public Result<IReadOnlyList<Rental>> GetActiveRentalsOf(int userId)
    {
        if (_users.GetById(userId) is null)
            return Result.Failure<IReadOnlyList<Rental>>($"Nie znaleziono użytkownika o id {userId}.");

        IReadOnlyList<Rental> active = _rentals.GetAll()
            .Where(r => r.User.Id == userId && r.IsActive)
            .ToList();
        return Result.Success(active);
    }

    public IReadOnlyList<Rental> GetActiveRentals() =>
        _rentals.GetAll().Where(r => r.IsActive).ToList();

    public IReadOnlyList<Rental> GetOverdueRentals()
    {
        var now = _clock.Now;
        return _rentals.GetAll()
            .Where(r => r.IsOverdue(now))
            .OrderBy(r => r.DueDate)
            .ToList();
    }

    private int CountActiveRentals(int userId) =>
        _rentals.GetAll().Count(r => r.User.Id == userId && r.IsActive);
}
