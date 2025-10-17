using HW15_Project.Domain.Entities;
using HW15_Project.Domain.Enums;
using HW15_Project.Infrastructure.Persistence;
using HW15_Project.Interfaces.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace HW15_Project.Infrastructure.Repositories
{
    public class EFReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _context;

        public EFReservationRepository(AppDbContext context)
        {
            _context = context;
        }

        public Reservation GetById(int id)
        {
            return _context.Reservations
                .Include(r => r.User)
                .Include(r => r.HotelRoom)
                .SingleOrDefault(r => r.Id == id)!;
        }

        public List<Reservation> GetByUserId(int userId)
        {
            return _context.Reservations
                .Include(r => r.HotelRoom)
                .Where(r => r.UserId == userId)
                .ToList();
        }

        public List<Reservation> GetByRoomId(int roomId)
        {
            return _context.Reservations
                .Where(r => r.RoomId == roomId)
                .ToList();
        }

        public List<Reservation> GetPendingRequests()
        {
            return _context.Reservations
                .Include(r => r.User)
                .Include(r => r.HotelRoom)
                .Where(r => r.Status == ReservationStatus.Pending)
                .ToList();
        }

        public List<Reservation> GetCancellationRequests()
        {
            return _context.Reservations
                .Include(r => r.User)
                .Include(r => r.HotelRoom)
                .Where(r => r.Status == ReservationStatus.CancellationRequested)
                .ToList();
        }

        public List<Reservation> GetConfirmedReservationsForRoom(int roomId)
        {
            return _context.Reservations
                .Where(r =>
                    r.RoomId == roomId
                    && r.Status == ReservationStatus.Confirmed
                )
                .ToList();
        }

        public void Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
        }

        public List<Reservation> GetAll()
        {
            return _context.Reservations
                .Include(r => r.User)
                .Include(r => r.HotelRoom)
                .ToList();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
