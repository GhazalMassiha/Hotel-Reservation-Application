

using ConsoleTables;
using HW15_Project.Domain.Entities;
using HW15_Project.Domain.Enums;

namespace HW15_Project.Interfaces.ServiceContracts
{
    public interface IReservationService
    {
        public Reservation RequestReservation(int userId, int roomId, DateTime checkIn, DateTime checkOut);
        public void ConfirmReservation(int reservationId);
        public void CancelReservation(int reservationId);
        public void RequestCancellation(int userId, int reservationId);
        public void PrintPendingRequests();
        public void PrintCancellationRequests();
        public void PrintUserReservations(int userId);
    }
}
