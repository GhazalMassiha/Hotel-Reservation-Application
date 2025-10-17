

namespace HW15_Project.Domain.Entities
{
    public class RoomDetail
    {
        public int RoomId { get; set; } 
        public string? Description { get; set; }
        public bool HasWifi { get; set; }
        public bool HasAirConditioner { get; set; }


        // --- Navigation Properties ---
        public HotelRoom HotelRoom { get; set; }
    }
}
