namespace EquipmentRental.Domain.Users;

public sealed class Student : User
{
    public Student(string firstName, string lastName, string studentNumber)
        : base(firstName, lastName)
    {
        if (string.IsNullOrWhiteSpace(studentNumber))
            throw new ArgumentException("Numer indeksu nie może być pusty.", nameof(studentNumber));
        StudentNumber = studentNumber.Trim();
    }

    public string StudentNumber { get; }
    public override UserType Type => UserType.Student;
}
