using HotelManagementSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementSystem.ViewModels
{
    public class BookingRecordViewModel
    {
        
        [Key]
        public int BookingRecordId { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string? Notes { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public int? ServiceTypeId { get; set; }
        public List<User> user { get; set; } = new List<User>();
        public List<Room> room { get; set; } = new List<Room>();
        public List<ServiceType> serviceType { get; set; } = new List<ServiceType>();
    }
}
