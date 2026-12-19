namespace EquipmentRental.Common;

/// <summary>
/// Abstrakcja czasu. Dzięki niej serwisy nie wołają DateTime.Now bezpośrednio,
/// a scenariusz demonstracyjny może "przewinąć" kalendarz, żeby pokazać spóźniony zwrot.
/// </summary>
public interface IClock
{
    DateTime Now { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}

public sealed class ManualClock : IClock
{
    public ManualClock(DateTime start) => Now = start;

    public DateTime Now { get; private set; }

    public void Advance(TimeSpan by)
    {
        if (by < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(by), "Czasu nie cofamy.");
        Now = Now.Add(by);
    }
}
