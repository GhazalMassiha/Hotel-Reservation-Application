

using ConsoleTables;
using HW15_Project.Domain.Entities;
using HW15_Project.Interfaces.RepositoryContracts;
using HW15_Project.Interfaces.ServiceContracts;

namespace HW15_Project.ApplicationServices.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepo;

        public RoomService(IRoomRepository roomRepo)
        {
            _roomRepo = roomRepo;
        }

        public HotelRoom CreateRoom(string roomNumber, int capacity, int pricePerNight, string description, bool hasWifi, bool hasAirConditioner)
        {
            HotelRoom existing = _roomRepo.GetByRoomNumber(roomNumber);
            if (existing != null)
            {
                throw new Exception("\nRoom Number Already Exists");
            }

            HotelRoom room = new HotelRoom();
            room.RoomNumber = roomNumber;
            room.Capacity = capacity;
            room.PricePerNight = pricePerNight;
            room.CreatedAt = DateTime.Now;

            RoomDetail detail = new RoomDetail();
            detail.Description = description;
            detail.HasWifi = hasWifi;
            detail.HasAirConditioner = hasAirConditioner;

            room.RoomDetail = detail;

            _roomRepo.Add(room);
            _roomRepo.SaveChanges();

            return room;
        }

        public void PrintAllRooms()
        {
            List<HotelRoom> roomsList = _roomRepo.GetAll();

            if (roomsList == null || roomsList.Count == 0)
            {
                Console.WriteLine("\nNo Rooms Found.");
                return;
            }

            var table = new ConsoleTable("Id", "RoomNumber", "Capacity", "PricePerNight", "Description", "HasWifi", "HasAC");

            foreach (var room in roomsList)
            {
                string desc = "";
                string hasWifi = "No";
                string hasAc = "No";
                if (room.RoomDetail != null)
                {
                    desc = room.RoomDetail.Description ?? "";
                    hasWifi = room.RoomDetail.HasWifi ? "Yes" : "No";
                    hasAc = room.RoomDetail.HasAirConditioner ? "Yes" : "No";
                }

                table.AddRow(
                    room.Id,
                    room.RoomNumber,
                    room.Capacity,
                    room.PricePerNight,
                    desc,
                    hasWifi,
                    hasAc
                );
            }

            table.Write();
        }
    }
}
