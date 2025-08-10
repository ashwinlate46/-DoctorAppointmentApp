using DoctorAppointApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
          : base(options)
        {

        }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.Code)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
