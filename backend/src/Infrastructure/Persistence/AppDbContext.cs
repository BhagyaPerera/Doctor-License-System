using Application.DoctorManagement.DTOs.Responses;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Doctor> Doctors => Set<Doctor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var doctor = modelBuilder.Entity<Doctor>();

            doctor.ToTable("Doctors");

            doctor.HasKey(x => x.Id);

            doctor.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            doctor.Property(x => x.FullName)
                .HasMaxLength(150)
                .IsRequired();

            doctor.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            doctor.Property(x => x.Specialization)
                .HasMaxLength(100)
                .IsRequired();

            doctor.Property(x => x.LicenseNumber)
                .HasMaxLength(50)
                .IsRequired();

            doctor.Property(x => x.LicenseExpiryDate)
                .HasColumnType("date")
                .IsRequired();

            doctor.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            doctor.Property(x => x.CreatedDate)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            doctor.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            doctor.HasIndex(x => x.LicenseNumber)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        }
    }
}
