using EquipmentRental.Domain;

namespace EquipmentRental.Persistence;

/// <summary>
/// Repozytorium w pamięci. Odpowiada też za generowanie unikalnych identyfikatorów
/// (kolejne liczby w obrębie danego typu obiektów).
/// </summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : Entity
{
    private readonly Dictionary<int, T> _items = new();
    private int _lastId;

    public T Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        entity.AssignId(++_lastId);
        _items.Add(entity.Id, entity);
        return entity;
    }

    public T? GetById(int id) => _items.GetValueOrDefault(id);

    public IReadOnlyList<T> GetAll() => _items.Values.OrderBy(e => e.Id).ToList();
}
