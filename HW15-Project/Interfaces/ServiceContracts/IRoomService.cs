

using HW15_Project.Domain.Entities;

namespace HW15_Project.Interfaces.ServiceContracts
{
    public interface IRoomService
    {
        HotelRoom CreateRoom(string roomNumber, int capacity, int pricePerNight, string description, bool hasWifi, bool hasAirConditioner);
        public void PrintAllRooms();
    }
}
