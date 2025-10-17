

using HW15_Project.Domain.Enums;

namespace HW15_Project.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }


        // --- Navigation Properties ---
        public User User { get; set; }
        public HotelRoom HotelRoom { get; set; }
    }
}
