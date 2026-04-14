using HotelManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.ViewModels
{
    public class ServiceTypeViewModel
    {
        [Key]
        public int ServiceTypeId { get; set; }
        public string? ServiceName { get; set; }
        [Range(0, double.MaxValue)]
        public double? Price { get; set; }
        public int UserId { get; set; }
        public List<User> user { get; set; } = new List<User>();
    }
}
