using EquipmentRental.Domain.Users;

namespace EquipmentRental.Policies;

public interface IRentalLimitPolicy
{
    int GetMaxActiveRentals(User user);
}

/// <summary>Limit zależny od typu użytkownika, odczytywany z RentalRules.</summary>
public sealed class UserTypeRentalLimitPolicy : IRentalLimitPolicy
{
    private readonly RentalRules _rules;

    public UserTypeRentalLimitPolicy(RentalRules rules) => _rules = rules;

    public int GetMaxActiveRentals(User user)
    {
        if (_rules.MaxActiveRentals.TryGetValue(user.Type, out var limit))
            return limit;

        throw new InvalidOperationException($"Brak zdefiniowanego limitu dla typu użytkownika {user.Type}.");
    }
}
