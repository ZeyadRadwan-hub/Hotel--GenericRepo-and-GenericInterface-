using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HotelManagementSystem.Models
{
    public class BookingRecord
    {
        [Key]
        public int BookingRecordId { get; set; }

        public DateTime CheckInDate { get; set; } = DateTime.Now;
        public DateTime CheckOutDate { get; set; }

        public double TotalPrice { get; set; }
        public string? Notes { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? user { get; set; }

        public int RoomId { get; set; }
        [ForeignKey("RoomId")]
        public Room? room { get; set; }

        public int? ServiceTypeId { get; set; }
        [ForeignKey("ServiceTypeId")]
        public ServiceType? serviceType { get; set; }
            /*
     * if (booking.CheckOutDate <= booking.CheckInDate)
        {

        ViewBag.Error = "";
        return View(booking);
        }
     */
    }
}
