

using HW15_Project.Domain.Entities;
using HW15_Project.Infrastructure.Persistence;
using HW15_Project.Interfaces.RepositoryContracts;

namespace HW15_Project.Infrastructure.Repositories
{
    public class EFUserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public EFUserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id)!;
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username)!;
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
