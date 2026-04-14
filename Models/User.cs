using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string ?UserName { get; set; }
        [EmailAddress]
        public string ? Email { get; set; }
        [Required]
        [StringLength(maximumLength: 50, MinimumLength = 8)]
        public string ? Password { get; set; }
        [Required]
        [StringLength(maximumLength:11,MinimumLength =11)]
        public string ? Phone {  get; set; }
        public List<BookingRecord> ? BookingRecords { get; set; }
        public List<Room> ? Rooms { get; set; }
        public List<ServiceType> ? ServiceTypes { get; set; }
    }
}
