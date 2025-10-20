using Microsoft.EntityFrameworkCore;
using hospital1.Models;

namespace hospital1.Data
{
    public class hospital1Context : DbContext
    {
        public hospital1Context(DbContextOptions<hospital1Context> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
