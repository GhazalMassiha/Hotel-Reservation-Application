

using HW15_Project.Domain.Entities;

namespace HW15_Project.Interfaces.RepositoryContracts
{
    public interface IUserRepository
    {
        User GetById(int id);
        User GetByUsername(string username);
        void Add(User user);
        List<User> GetAll();
        void SaveChanges();
    }
}
