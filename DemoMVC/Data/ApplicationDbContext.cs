using DemoMVC.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<HospitalStaff> StaffMembers => Set<HospitalStaff>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Nurse> Nurses => Set<Nurse>();
        public DbSet<AdministrativeStaff> AdministrativeStaffs => Set<AdministrativeStaff>();
        public DbSet<Consultation> Consultations => Set<Consultation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");

                entity.Property(p => p.MedicalRecordNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(p => p.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.DateOfBirth)
                    .IsRequired();

                entity.Property(p => p.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(p => p.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(p => p.ConcurrencyToken)
                    .IsRequired()
                    .IsConcurrencyToken();

                entity.HasIndex(p => p.MedicalRecordNumber).IsUnique();
                entity.HasIndex(p => p.Email).IsUnique();
                entity.HasIndex(p => p.LastName);
                entity.HasIndex(p => new { p.LastName, p.FirstName });

                entity.ComplexProperty(p => p.Address, address =>
                {
                    address.Property(a => a.Street)
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnName("Street");

                    address.Property(a => a.City)
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnName("City");

                    address.Property(a => a.PostalCode)
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnName("PostalCode");

                    address.Property(a => a.Country)
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnName("Country");
                });
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Departments");

                entity.Property(d => d.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(d => d.Location)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.ComplexProperty(d => d.ContactAddress, address =>
                {
                    address.Property(a => a.Street)
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnName("ContactStreet");

                    address.Property(a => a.City)
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnName("ContactCity");

                    address.Property(a => a.PostalCode)
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnName("ContactPostalCode");

                    address.Property(a => a.Country)
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnName("ContactCountry");
                });

                entity.HasOne(d => d.HeadDoctor)
                    .WithMany()
                    .HasForeignKey(d => d.HeadDoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.ParentDepartment)
                    .WithMany(d => d.SubDepartments)
                    .HasForeignKey(d => d.ParentDepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HospitalStaff>(entity =>
            {
                entity.ToTable("StaffMembers");

                entity.Property(s => s.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.HireDate)
                    .IsRequired();

                entity.Property(s => s.Salary)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(s => s.DepartmentId);

                entity.HasDiscriminator<string>("StaffType")
                    .HasValue<Doctor>("Doctor")
                    .HasValue<Nurse>("Nurse")
                    .HasValue<AdministrativeStaff>("AdministrativeStaff");

                entity.HasOne(s => s.Department)
                    .WithMany(d => d.StaffMembers)
                    .HasForeignKey(s => s.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.Property(d => d.Specialty)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(d => d.LicenseNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(d => d.LicenseNumber)
                    .IsUnique();
            });

            modelBuilder.Entity<Nurse>(entity =>
            {
                entity.Property(n => n.Service)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(n => n.Grade)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<AdministrativeStaff>(entity =>
            {
                entity.Property(a => a.Function)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Consultation>(entity =>
            {
                entity.ToTable("Consultations");

                entity.Property(c => c.ConsultationDate)
                    .IsRequired();

                entity.Property(c => c.Status)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(c => c.Notes)
                    .HasMaxLength(1000);

                entity.HasOne(c => c.Patient)
                    .WithMany(p => p.Consultations)
                    .HasForeignKey(c => c.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Doctor)
                    .WithMany(d => d.Consultations)
                    .HasForeignKey(c => c.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(c => new { c.PatientId, c.DoctorId, c.ConsultationDate })
                    .IsUnique();

                entity.HasIndex(c => c.ConsultationDate);
                entity.HasIndex(c => new { c.DoctorId, c.ConsultationDate });
                entity.HasIndex(c => new { c.PatientId, c.ConsultationDate });
            });
        }
    }
}