using Microsoft.EntityFrameworkCore;
using HW15_Project.Domain.Entities;
using HW15_Project.Infrastructure.Persistence;
using HW15_Project.Interfaces.RepositoryContracts;

namespace HW15_Project.Infrastructure.Repositories
{
    public class EFRoomRepository : IRoomRepository
    {
        private readonly AppDbContext _context;

        public EFRoomRepository(AppDbContext context)
        {
            _context = context;
        }

        public HotelRoom GetById(int id)
        {
            return _context.HotelRooms
                .Include(r => r.RoomDetail)
                .FirstOrDefault(r => r.Id == id)!;
        }

        public HotelRoom GetByRoomNumber(string roomNumber)
        {
            return _context.HotelRooms
                .Include(r => r.RoomDetail)
                .FirstOrDefault(r => r.RoomNumber == roomNumber)!;
        }

        public void Add(HotelRoom room)
        {
            _context.HotelRooms.Add(room);
        }

        public List<HotelRoom> GetAll()
        {
            return _context.HotelRooms
                .Include(r => r.RoomDetail)
                .ToList();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
