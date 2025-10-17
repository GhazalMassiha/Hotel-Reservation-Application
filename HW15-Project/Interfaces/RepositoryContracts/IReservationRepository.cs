
using HW15_Project.Domain.Entities;

namespace HW15_Project.Interfaces.RepositoryContracts
{
    public interface IReservationRepository
    {
        Reservation GetById(int id);
        List<Reservation> GetByUserId(int userId);
        List<Reservation> GetByRoomId(int roomId);
        List<Reservation> GetPendingRequests();
        List<Reservation> GetCancellationRequests();
        List<Reservation> GetConfirmedReservationsForRoom(int roomId);

        void Add(Reservation reservation);
        List<Reservation> GetAll();
        void SaveChanges();
    }
}
