


using HW15_Project.Domain.Entities;
using HW15_Project.Domain.Enums;

namespace HW15_Project.Interfaces.ServiceContracts
{
    public interface IUserService
    {
        public User Login(string username, string password);
        public User Register(string username, string password, RoleEnum role);
        public void PrintAllUsers();
    }
}
