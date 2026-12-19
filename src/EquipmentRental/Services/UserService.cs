using EquipmentRental.Domain.Users;
using EquipmentRental.Persistence;

namespace EquipmentRental.Services;

public sealed class UserService
{
    private readonly IRepository<User> _users;

    public UserService(IRepository<User> users) => _users = users;

    public User Register(User user) => _users.Add(user);

    public User? Find(int id) => _users.GetById(id);

    public IReadOnlyList<User> GetAll() => _users.GetAll();
}
