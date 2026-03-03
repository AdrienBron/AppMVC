using DemoMVC.Data.Entities;

namespace DemoMVC.Data.Repositories
{
    public interface IPatientRepository
    {
        Task<Patient?> GetByIdAsync(int id);
        Task<Patient?> GetByMedicalRecordNumberAsync(string medicalRecordNumber);
        Task<bool> ExistsByMedicalRecordNumberAsync(string medicalRecordNumber);
        Task<bool> ExistsByEmailAsync(string email);
        Task AddAsync(Patient patient);
    }
}