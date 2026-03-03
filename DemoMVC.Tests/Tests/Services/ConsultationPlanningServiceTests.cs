using DemoMVC.Data.Entities;
using DemoMVC.Data.Repositories;
using DemoMVC.Models.Requests;
using DemoMVC.Services;
using Moq;
using Xunit;

namespace DemoMVC.Tests.Services
{
    public class ConsultationPlanningServiceTests
    {
        [Fact]
        public async Task ScheduleAsync_ShouldCreateConsultation_WhenDataIsValid()
        {
            var patientRepositoryMock = new Mock<IPatientRepository>();
            var doctorRepositoryMock = new Mock<IDoctorRepository>();
            var consultationRepositoryMock = new Mock<IConsultationRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            Consultation? addedConsultation = null;

            patientRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Patient
                {
                    Id = 1,
                    MedicalRecordNumber = "MRN-0001",
                    FirstName = "Alice",
                    LastName = "Durand",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Address = new Address
                    {
                        Street = "1 rue A",
                        City = "Paris",
                        PostalCode = "75001",
                        Country = "France"
                    },
                    PhoneNumber = "0102030405",
                    Email = "alice@example.com"
                });

            doctorRepositoryMock
                .Setup(r => r.GetByIdAsync(2))
                .ReturnsAsync(new Doctor
                {
                    Id = 2,
                    FirstName = "Jean",
                    LastName = "Dupont",
                    HireDate = new DateTime(2020, 1, 1),
                    Salary = 5000m,
                    Specialty = "Cardiologue",
                    LicenseNumber = "LIC-001",
                    DepartmentId = 1
                });

            consultationRepositoryMock
                .Setup(r => r.ExistsConflictAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(false);

            consultationRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Consultation>()))
                .Callback<Consultation>(c => addedConsultation = c)
                .Returns(Task.CompletedTask);

            unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var service = new ConsultationPlanningService(
                patientRepositoryMock.Object,
                doctorRepositoryMock.Object,
                consultationRepositoryMock.Object,
                unitOfWorkMock.Object);

            var request = new ScheduleConsultationRequest
            {
                PatientId = 1,
                DoctorId = 2,
                ConsultationDate = new DateTime(2026, 4, 10, 10, 0, 0),
                Notes = "Première visite"
            };

            var result = await service.ScheduleAsync(request);

            Assert.NotNull(result);
            Assert.NotNull(addedConsultation);
            Assert.Equal("Planned", addedConsultation!.Status);
            Assert.Equal(1, addedConsultation.PatientId);
            Assert.Equal(2, addedConsultation.DoctorId);

            consultationRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Consultation>()), Times.Once);
            unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ScheduleAsync_ShouldThrow_WhenConflictExists()
        {
            var patientRepositoryMock = new Mock<IPatientRepository>();
            var doctorRepositoryMock = new Mock<IDoctorRepository>();
            var consultationRepositoryMock = new Mock<IConsultationRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            patientRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Patient
                {
                    Id = 1,
                    MedicalRecordNumber = "MRN-0001",
                    FirstName = "Alice",
                    LastName = "Durand",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Address = new Address
                    {
                        Street = "1 rue A",
                        City = "Paris",
                        PostalCode = "75001",
                        Country = "France"
                    },
                    PhoneNumber = "0102030405",
                    Email = "alice@example.com"
                });

            doctorRepositoryMock
                .Setup(r => r.GetByIdAsync(2))
                .ReturnsAsync(new Doctor
                {
                    Id = 2,
                    FirstName = "Jean",
                    LastName = "Dupont",
                    HireDate = new DateTime(2020, 1, 1),
                    Salary = 5000m,
                    Specialty = "Cardiologue",
                    LicenseNumber = "LIC-001",
                    DepartmentId = 1
                });

            consultationRepositoryMock
                .Setup(r => r.ExistsConflictAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
                .ReturnsAsync(true);

            var service = new ConsultationPlanningService(
                patientRepositoryMock.Object,
                doctorRepositoryMock.Object,
                consultationRepositoryMock.Object,
                unitOfWorkMock.Object);

            var request = new ScheduleConsultationRequest
            {
                PatientId = 1,
                DoctorId = 2,
                ConsultationDate = new DateTime(2026, 4, 10, 10, 0, 0)
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ScheduleAsync(request));

            consultationRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Consultation>()), Times.Never);
            unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}