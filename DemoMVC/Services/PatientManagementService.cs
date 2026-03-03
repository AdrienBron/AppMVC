using DemoMVC.Data.Entities;
using DemoMVC.Data.Repositories;
using DemoMVC.Models.Requests;

namespace DemoMVC.Services
{
    public class PatientManagementService : IPatientManagementService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PatientManagementService(
            IPatientRepository patientRepository,
            IUnitOfWork unitOfWork)
        {
            _patientRepository = patientRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Patient> CreateAsync(CreatePatientRequest request)
        {
            if (request.DateOfBirth >= DateTime.Today)
                throw new InvalidOperationException("La date de naissance doit être dans le passé.");

            if (await _patientRepository.ExistsByMedicalRecordNumberAsync(request.MedicalRecordNumber))
                throw new InvalidOperationException("Le numéro de dossier existe déjà.");

            if (await _patientRepository.ExistsByEmailAsync(request.Email))
                throw new InvalidOperationException("L'email existe déjà.");

            var patient = new Patient
            {
                MedicalRecordNumber = request.MedicalRecordNumber,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Address = new Address
                {
                    Street = request.Street,
                    City = request.City,
                    PostalCode = request.PostalCode,
                    Country = request.Country
                },
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                ConcurrencyToken = Guid.NewGuid()
            };

            await _patientRepository.AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            return patient;
        }
    }
}