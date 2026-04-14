using HotelManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.ViewModels
{
    public class RoomViewModel
    {
        [Key]
        public int RoomId { get; set; }
        public int? RoomNumber { get; set; }
        [Required]
        public string? RoomType { get; set; }
        [Range(1, int.MaxValue)]
        public double? PricePerNight { get; set; }
        public string? Status { get; set; }
        public int? UserId { get; set; }
        public List<User> user { get; set; } = new List<User>();

    }
}
