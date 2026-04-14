using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.Models
{
    public class ServiceType
    {
        [Key]
        public int ServiceTypeId { get; set; }
        public string ? ServiceName { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Price Must be greater than 0")]
        public double ? Price { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User ? user { get; set; }
        public List<BookingRecord> ? BookingRecords { get; set; }

    }
}
