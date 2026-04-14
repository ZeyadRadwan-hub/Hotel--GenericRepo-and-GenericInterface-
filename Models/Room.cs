using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }
        public int ? RoomNumber { get; set; }
        [Required]
        public string ? RoomType { get; set; }
        [Range(1,int.MaxValue, ErrorMessage = "Capacity must be greater than 0")]
        public double ? PricePerNight { get; set; }
        public string Status { get; set; } = "Available";
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User ? user { get; set; }
        public List<BookingRecord> ? BookingRecords { get; set; }

    }
}
