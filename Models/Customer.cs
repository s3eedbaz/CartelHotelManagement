
using System.ComponentModel.DataAnnotations;

namespace CartelHotelManagement.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();
    }
}
