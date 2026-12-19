using EquipmentRental.Domain;

namespace EquipmentRental.Persistence;

/// <summary>
/// Minimalny kontrakt przechowywania. Serwisy zależą od interfejsu, więc
/// zamiana pamięci na plik JSON czy bazę nie wymaga zmian w logice biznesowej.
/// </summary>
public interface IRepository<T> where T : Entity
{
    T Add(T entity);
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
}
