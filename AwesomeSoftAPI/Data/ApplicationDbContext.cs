using AwesomeSoftAPI.Models.DB;
using Microsoft.EntityFrameworkCore;

namespace AwesomeSoftAPI.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Meeting> Meeting { get; set; }
        public DbSet<MeetingRoom> MeetingRoom { get; set; }
        public DbSet<Participant> Participant { get; set; }
    }
}
