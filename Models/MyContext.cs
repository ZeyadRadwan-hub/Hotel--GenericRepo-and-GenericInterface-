using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Models
{
    public class MyContext:DbContext
    {
       public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<BookingRecord> BookingRecords { get; set; }
    }
}
