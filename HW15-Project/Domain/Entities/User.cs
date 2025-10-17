

using HW15_Project.Domain.Enums;

namespace HW15_Project.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }    
        public string Password { get; set; }   
        public RoleEnum Role { get; set; }
        public DateTime CreatedAt { get; set; }


        // --- Navigation Properties ---
        public List<Reservation>? Reservations { get; set; }
                                                            
    }
}
