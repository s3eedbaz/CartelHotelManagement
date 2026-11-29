
using System.ComponentModel.DataAnnotations;

namespace CartelHotelManagement.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Required]
        public int RoomId { get; set; }

        public Room? Room { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckIn { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOut { get; set; }

        [Range(1, 20)]
        public int Guests { get; set; } = 1;

        [StringLength(1000)]
        public string? SpecialRequests { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}
