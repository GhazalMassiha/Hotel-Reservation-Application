

namespace HW15_Project.Domain.Entities
{
    public class HotelRoom
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }   
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public DateTime CreatedAt { get; set; }


        // --- Navigation Properties ---
        public RoomDetail RoomDetail { get; set; }
        public List<Reservation>? Reservations { get; set; }
    }
}
