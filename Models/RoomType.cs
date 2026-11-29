
using System.ComponentModel.DataAnnotations;

namespace CartelHotelManagement.Models
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        public ICollection<Room> Rooms { get; set; }
            = new List<Room>();
    }
}
