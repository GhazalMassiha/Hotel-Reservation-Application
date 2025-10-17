

using ConsoleTables;
using HW15_Project.Domain.Entities;
using HW15_Project.Domain.Enums;
using HW15_Project.Interfaces.RepositoryContracts;
using HW15_Project.Interfaces.ServiceContracts;

namespace HW15_Project.ApplicationServices.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }


        public User Login(string username, string password)
        {
            User user = _userRepo.GetByUsername(username);
            if (user == null || user.Password != password)
            {
                throw new Exception("\nInvalid Credentials");
            }
            return user;
        }


        public User Register(string username, string password, RoleEnum role)
        {
            User exists = _userRepo.GetByUsername(username);
            if (exists != null)
            {
                throw new Exception("\nUsername Already Exists");
            }

            User user = new User();
            user.Username = username;
            user.Password = password;
            user.Role = role;
            user.CreatedAt = DateTime.Now;

            _userRepo.Add(user);
            _userRepo.SaveChanges();

            return user;
        }

        public void PrintAllUsers()
        {
            var users = _userRepo.GetAll();  

            if (users == null || users.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nNo Users Found.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Id", "Username", "Role", "CreatedAt");

            foreach (var u in users)
            {
                table.AddRow(
                    u.Id,
                    u.Username,
                    u.Role.ToString(),
                    u.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                );
            }

            table.Write();
        }
    }
}
