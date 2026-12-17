using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Data;

public class ClinicDbContext : DbContext
{
    public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
    {
    }

    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Clinic>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(120).IsRequired();
            entity.Property(c => c.City).HasMaxLength(80).IsRequired();
            entity.Property(c => c.AddressLine).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Phone).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.Property(d => d.FullName).HasMaxLength(120).IsRequired();
            entity.Property(d => d.Specialty).HasMaxLength(80).IsRequired();
            entity.Property(d => d.Email).HasMaxLength(200).IsRequired();
            entity.Property(d => d.Bio).HasMaxLength(600);
            entity.HasIndex(d => d.Email).IsUnique();

            entity.HasOne(d => d.Clinic)
                  .WithMany(c => c.Doctors)
                  .HasForeignKey(d => d.ClinicId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            // Two windows on the same weekday are allowed (split shifts); the same window twice is not.
            entity.HasIndex(s => new { s.DoctorId, s.DayOfWeek, s.StartTime }).IsUnique();

            entity.HasOne(s => s.Doctor)
                  .WithMany(d => d.Schedules)
                  .HasForeignKey(s => s.DoctorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.Property(p => p.FullName).HasMaxLength(120).IsRequired();
            entity.Property(p => p.Email).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Phone).HasMaxLength(30).IsRequired();
            entity.HasIndex(p => p.Email).IsUnique();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.Property(a => a.Notes).HasMaxLength(500);
            entity.Property(a => a.CancellationReason).HasMaxLength(300);
            entity.Property(a => a.Status).HasConversion<int>().IsConcurrencyToken();

            // THE double-booking guarantee lives here, not in C#: one live booking per doctor per start time.
            // Cancelled rows fall outside the filter, which is what makes "cancel frees the slot" true at the
            // database level as well as in the service layer.
            entity.HasIndex(a => new { a.DoctorId, a.StartsAt })
                  .IsUnique()
                  .HasFilter("[Status] <> 2")
                  .HasDatabaseName("IX_Appointments_DoctorId_StartsAt_NotCancelled");

            entity.HasIndex(a => new { a.PatientId, a.StartsAt });

            entity.HasOne(a => a.Doctor)
                  .WithMany(d => d.Appointments)
                  .HasForeignKey(a => a.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Patient)
                  .WithMany(p => p.Appointments)
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(400).IsRequired();
            entity.Property(u => u.Role).HasConversion<int>();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Doctor)
                  .WithMany()
                  .HasForeignKey(u => u.DoctorId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(u => u.Patient)
                  .WithMany()
                  .HasForeignKey(u => u.PatientId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Clinic>().HasData(SeedData.Clinics);
        modelBuilder.Entity<Doctor>().HasData(SeedData.Doctors);
        modelBuilder.Entity<DoctorSchedule>().HasData(SeedData.DoctorSchedules);
        modelBuilder.Entity<Patient>().HasData(SeedData.Patients);
        modelBuilder.Entity<Appointment>().HasData(SeedData.Appointments);
    }
}
