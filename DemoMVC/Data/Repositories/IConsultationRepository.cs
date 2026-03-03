using DemoMVC.Data.Entities;

namespace DemoMVC.Data.Repositories
{
    public interface IConsultationRepository
    {
        Task<bool> ExistsConflictAsync(int patientId, int doctorId, DateTime consultationDate);
        Task AddAsync(Consultation consultation);
    }
}