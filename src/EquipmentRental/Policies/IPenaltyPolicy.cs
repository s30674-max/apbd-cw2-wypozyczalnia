using EquipmentRental.Domain.Rentals;

namespace EquipmentRental.Policies;

public interface IPenaltyPolicy
{
    decimal CalculatePenalty(Rental rental, DateTime returnedAt);
}

/// <summary>
/// Reguła kary: stała stawka za każdy ROZPOCZĘTY dzień po terminie, z górnym limitem.
/// Zwrot 3 godziny po terminie = 1 dzień kary.
/// </summary>
public sealed class DailyLateFeePolicy : IPenaltyPolicy
{
    private readonly RentalRules _rules;

    public DailyLateFeePolicy(RentalRules rules) => _rules = rules;

    public decimal CalculatePenalty(Rental rental, DateTime returnedAt)
    {
        var delay = returnedAt - rental.DueDate;
        if (delay <= TimeSpan.Zero)
            return 0m;

        var startedDaysLate = (int)Math.Ceiling(delay.TotalDays);
        return Math.Min(startedDaysLate * _rules.LateFeePerDay, _rules.MaxLateFee);
    }
}
