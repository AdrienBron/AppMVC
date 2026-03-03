using DemoMVC.Data.Entities;
using DemoMVC.Data.Repositories;
using DemoMVC.Models.Requests;
using DemoMVC.Services;
using Moq;
using Xunit;

namespace DemoMVC.Tests.Services
{
    public class PatientManagementServiceTests
    {
        [Fact]
        public async Task CreateAsync_ShouldCreatePatient_WhenDataIsValid()
        {
            var patientRepositoryMock = new Mock<IPatientRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            Patient? addedPatient = null;

            patientRepositoryMock
                .Setup(r => r.ExistsByMedicalRecordNumberAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            patientRepositoryMock
                .Setup(r => r.ExistsByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            patientRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Patient>()))
                .Callback<Patient>(p => addedPatient = p)
                .Returns(Task.CompletedTask);

            unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var service = new PatientManagementService(
                patientRepositoryMock.Object,
                unitOfWorkMock.Object);

            var request = new CreatePatientRequest
            {
                MedicalRecordNumber = "MRN-1000",
                FirstName = "Alice",
                LastName = "Durand",
                DateOfBirth = new DateTime(1995, 6, 10),
                Street = "10 rue A",
                City = "Paris",
                PostalCode = "75001",
                Country = "France",
                PhoneNumber = "0102030405",
                Email = "alice@example.com"
            };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.NotNull(addedPatient);
            Assert.Equal("MRN-1000", addedPatient!.MedicalRecordNumber);
            Assert.Equal("Alice", addedPatient.FirstName);
            Assert.Equal("Paris", addedPatient.Address.City);

            patientRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Patient>()), Times.Once);
            unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenMedicalRecordNumberAlreadyExists()
        {
            var patientRepositoryMock = new Mock<IPatientRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            patientRepositoryMock
                .Setup(r => r.ExistsByMedicalRecordNumberAsync(It.IsAny<string>()))
                .ReturnsAsync(true);

            var service = new PatientManagementService(
                patientRepositoryMock.Object,
                unitOfWorkMock.Object);

            var request = new CreatePatientRequest
            {
                MedicalRecordNumber = "MRN-1000",
                FirstName = "Alice",
                LastName = "Durand",
                DateOfBirth = new DateTime(1995, 6, 10),
                Street = "10 rue A",
                City = "Paris",
                PostalCode = "75001",
                Country = "France",
                PhoneNumber = "0102030405",
                Email = "alice@example.com"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(request));

            patientRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Patient>()), Times.Never);
            unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}