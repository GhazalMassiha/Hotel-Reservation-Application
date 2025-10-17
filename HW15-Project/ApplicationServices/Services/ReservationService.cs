

using ConsoleTables;
using HW15_Project.Domain.Entities;
using HW15_Project.Domain.Enums;
using HW15_Project.Interfaces.RepositoryContracts;
using HW15_Project.Interfaces.ServiceContracts;

namespace HW15_Project.ApplicationServices.Services
{
    public class ReservationService : IReservationService
    {

        private readonly IReservationRepository _reservationRepo;
        private readonly IRoomRepository _roomRepo;

        public ReservationService(IReservationRepository reservationRepo, IRoomRepository roomRepo)
        {
            _reservationRepo = reservationRepo;
            _roomRepo = roomRepo;
        }

        public Reservation RequestReservation(int userId, int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (checkOut <= checkIn)
                throw new Exception("\nCheck-Out Date Must Be After Check-In Date.");

            var room = _roomRepo.GetById(roomId);

            if (room == null)
                throw new Exception("\nRoom Not Found.");

            var existing = _reservationRepo.GetByRoomId(roomId);

            bool overlaps = existing.Any(r =>
               r.Status != ReservationStatus.Canceled
               && !(checkOut <= r.CheckInDate || checkIn >= r.CheckOutDate)
           );

            if (overlaps)
                throw new Exception("\nRoom Is Already Booked (or Requested) During That Period.");

            var reservation = new Reservation
            {
                UserId = userId,
                RoomId = roomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                Status = ReservationStatus.Pending,
                CreatedAt = DateTime.Now
            };

            _reservationRepo.Add(reservation);
            _reservationRepo.SaveChanges();

            return reservation;
        }

        public void ConfirmReservation(int reservationId)
        {
            var res = _reservationRepo.GetById(reservationId);
            if (res == null)
                throw new Exception("\nReservation Not Found.");

            if (res.Status != ReservationStatus.Pending)
                throw new Exception("\nOnly Pending Reservations Can Be Confirmed.");

            var confirmed = _reservationRepo.GetConfirmedReservationsForRoom(res.RoomId);

            bool conflict = confirmed.Any(r =>
                r.Id != res.Id &&
                !(res.CheckOutDate <= r.CheckInDate || res.CheckInDate >= r.CheckOutDate)
            );
            if (conflict)
                throw new Exception("\nCannot Confirm — Room Already Confirmed For Overlapping Period.");

            res.Status = ReservationStatus.Confirmed;
            _reservationRepo.SaveChanges();
        }

        public void CancelReservation(int reservationId)
        {
            var res = _reservationRepo.GetById(reservationId);
            if (res == null)
                throw new Exception("\nReservation Not Found.");

            if (res.Status == ReservationStatus.Canceled)
                throw new Exception("\nReservation Is Already Canceled.");

            if (res.Status != ReservationStatus.CancellationRequested)
                throw new Exception("\nCannot Cancel Reservation Without Request From User!");

            res.Status = ReservationStatus.Canceled;
            _reservationRepo.SaveChanges();
        }

        public void RequestCancellation(int userId, int reservationId)
        {
            var res = _reservationRepo.GetById(reservationId);
            if (res == null)
                throw new Exception("\nReservation Not Found.");

            if (res.UserId != userId)
                throw new Exception("\nYou Can Only Request Cancellation For Your Own Reservations.");

            if (res.Status == ReservationStatus.Canceled)
                throw new Exception("\nReservation Already Canceled.");

            if (res.Status == ReservationStatus.Pending)
                throw new Exception("\nCannot Request Cancellation Of A Reservation That Is Still Pending.");

            if (res.Status == ReservationStatus.CancellationRequested)
                throw new Exception("\nCancellation Already Requested.");

            if (res.Status != ReservationStatus.Confirmed)
                throw new Exception("\nOnly Confirmed Reservations Can Request Cancellation.");

            res.Status = ReservationStatus.CancellationRequested;
            _reservationRepo.SaveChanges();
        }

        public void PrintPendingRequests()
        {
            var list = _reservationRepo.GetPendingRequests();
            if (!list.Any())
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nNo Pending Reservation Requests.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Id", "UserId", "RoomId", "CheckIn", "CheckOut", "Status");
            foreach (var r in list)
            {
                table.AddRow(
                    r.Id,
                    r.UserId,
                    r.RoomId,
                    r.CheckInDate.ToString("yyyy-MM-dd"),
                    r.CheckOutDate.ToString("yyyy-MM-dd"),
                    r.Status.ToString()
                );
            }
            table.Write();
        }

        public void PrintCancellationRequests()
        {
            var list = _reservationRepo.GetCancellationRequests();
            if (!list.Any())
            {
                Console.ForegroundColor = ConsoleColor.Cyan;    
                Console.WriteLine("\nNo Cancellation Requests.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Id", "UserId", "RoomId", "CheckIn", "CheckOut", "Status");
            foreach (var r in list)
            {
                table.AddRow(
                    r.Id,
                    r.UserId,
                    r.RoomId,
                    r.CheckInDate.ToString("yyyy-MM-dd"),
                    r.CheckOutDate.ToString("yyyy-MM-dd"),
                    r.Status.ToString()
                );
            }
            table.Write();
        }

        public void PrintUserReservations(int userId)
        {
            var list = _reservationRepo.GetByUserId(userId);
            if (!list.Any())
            {
                Console.ForegroundColor= ConsoleColor.Cyan;
                Console.WriteLine("\nNo Reservations Found.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Id", "RoomId", "CheckIn", "CheckOut", "Status");
            foreach (var r in list)
            {
                table.AddRow(
                    r.Id,
                    r.RoomId,
                    r.CheckInDate.ToString("yyyy-MM-dd"),
                    r.CheckOutDate.ToString("yyyy-MM-dd"),
                    r.Status.ToString()
                );
            }
            table.Write();
        }
    }
}
