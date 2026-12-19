namespace EquipmentRental.Domain.Users;

public sealed class Employee : User
{
    public Employee(string firstName, string lastName, string department)
        : base(firstName, lastName)
    {
        if (string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("Jednostka nie może być pusta.", nameof(department));
        Department = department.Trim();
    }

    public string Department { get; }
    public override UserType Type => UserType.Employee;
}
