namespace EquipmentRental.Domain.Users;

/// <summary>
/// Użytkownik wypożyczalni. Celowo NIE zawiera limitu wypożyczeń –
/// limit to reguła biznesowa, która żyje w jednym miejscu (RentalRules / IRentalLimitPolicy).
/// </summary>
public abstract class User : Entity
{
    protected User(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Imię nie może być puste.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Nazwisko nie może być puste.", nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    public string FirstName { get; }
    public string LastName { get; }
    public string FullName => $"{FirstName} {LastName}";

    public abstract UserType Type { get; }

    public override string ToString() => $"#{Id} {FullName} ({Type})";
}
