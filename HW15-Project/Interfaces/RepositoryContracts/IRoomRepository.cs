

using HW15_Project.Domain.Entities;

namespace HW15_Project.Interfaces.RepositoryContracts
{
    public interface IRoomRepository
    {
        HotelRoom GetById(int id);
        HotelRoom GetByRoomNumber(string roomNumber);
        void Add(HotelRoom room);
        List<HotelRoom> GetAll();
        void SaveChanges();
    }
}
