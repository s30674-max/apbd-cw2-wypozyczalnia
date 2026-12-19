using EquipmentRental.Domain.Inventory;
using EquipmentRental.Domain.Users;

namespace EquipmentRental.Domain.Rentals;

/// <summary>
/// Pojedyncze wypożyczenie: kto, co, kiedy, na jak długo, kiedy faktycznie oddał i z jaką karą.
/// Sama wysokość kary jest liczona przez IPenaltyPolicy – Rental tylko ją zapamiętuje.
/// </summary>
public sealed class Rental : Entity
{
    public Rental(User user, Equipment equipment, DateTime rentedAt, int rentalDays)
    {
        if (rentalDays <= 0)
            throw new ArgumentOutOfRangeException(nameof(rentalDays), "Okres wypożyczenia musi być dodatni.");

        User = user ?? throw new ArgumentNullException(nameof(user));
        Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        RentedAt = rentedAt;
        RentalDays = rentalDays;
        DueDate = rentedAt.AddDays(rentalDays);
    }

    public User User { get; }
    public Equipment Equipment { get; }
    public DateTime RentedAt { get; }
    public int RentalDays { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnedAt { get; private set; }
    public decimal Penalty { get; private set; }

    public bool IsActive => ReturnedAt is null;

    public bool IsOverdue(DateTime now) => IsActive && now > DueDate;

    /// <summary>null dopóki sprzęt nie wrócił; potem informacja, czy zwrot był terminowy.</summary>
    public bool? WasReturnedOnTime => ReturnedAt is null ? null : ReturnedAt <= DueDate;

    public void CompleteReturn(DateTime returnedAt, decimal penalty)
    {
        if (!IsActive)
            throw new InvalidOperationException("To wypożyczenie zostało już zakończone.");
        if (returnedAt < RentedAt)
            throw new ArgumentException("Data zwrotu nie może być wcześniejsza niż data wypożyczenia.", nameof(returnedAt));
        if (penalty < 0)
            throw new ArgumentOutOfRangeException(nameof(penalty), "Kara nie może być ujemna.");

        ReturnedAt = returnedAt;
        Penalty = penalty;
    }

    public override string ToString() => $"#{Id} {Equipment.Name} -> {User.FullName}";
}
