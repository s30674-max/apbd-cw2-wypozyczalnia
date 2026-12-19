namespace EquipmentRental.Domain;

/// <summary>
/// Wspólna baza dla obiektów domenowych posiadających tożsamość.
/// Identyfikator nadaje repozytorium w momencie zapisu – obiekt domenowy
/// nie musi wiedzieć, skąd się bierze kolejny numer.
/// </summary>
public abstract class Entity
{
    public int Id { get; private set; }

    internal void AssignId(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException($"Obiekt ma już przypisany identyfikator {Id}.");
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator musi być dodatni.");

        Id = id;
    }
}
