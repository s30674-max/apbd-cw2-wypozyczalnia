using EquipmentRental.Common;
using EquipmentRental.Domain.Inventory;
using EquipmentRental.Persistence;

namespace EquipmentRental.Services;

/// <summary>Zarządzanie stanem magazynu: dodawanie sprzętu, przeglądanie, wyłączanie z użytku.</summary>
public sealed class EquipmentService
{
    private readonly IRepository<Equipment> _equipment;

    public EquipmentService(IRepository<Equipment> equipment) => _equipment = equipment;

    public Equipment Add(Equipment equipment) => _equipment.Add(equipment);

    public IReadOnlyList<Equipment> GetAll() => _equipment.GetAll();

    public IReadOnlyList<Equipment> GetAvailable() =>
        _equipment.GetAll().Where(e => e.IsAvailable).ToList();

    public Result MarkAsUnavailable(int equipmentId, string reason)
    {
        var equipment = _equipment.GetById(equipmentId);
        if (equipment is null)
            return Result.Failure($"Nie znaleziono sprzętu o id {equipmentId}.");
        if (equipment.Status == EquipmentStatus.Rented)
            return Result.Failure($"{equipment.Name} jest obecnie wypożyczony – najpierw przyjmij zwrot.");
        if (equipment.Status == EquipmentStatus.Unavailable)
            return Result.Failure($"{equipment.Name} jest już oznaczony jako niedostępny.");
        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure("Podaj powód niedostępności.");

        equipment.MarkAsUnavailable(reason);
        return Result.Success();
    }

    public Result MarkAsAvailable(int equipmentId)
    {
        var equipment = _equipment.GetById(equipmentId);
        if (equipment is null)
            return Result.Failure($"Nie znaleziono sprzętu o id {equipmentId}.");
        if (equipment.Status != EquipmentStatus.Unavailable)
            return Result.Failure($"{equipment.Name} nie jest oznaczony jako niedostępny.");

        equipment.MarkAsAvailable();
        return Result.Success();
    }
}
