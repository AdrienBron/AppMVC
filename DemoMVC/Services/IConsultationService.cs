using DemoMVC.Data.Entities;
using DemoMVC.Models;

namespace DemoMVC.Services
{
    public interface IConsultationService
    {
        Task<Consultation> ScheduleAsync(Consultation consultation);
        Task<bool> UpdateStatusAsync(int consultationId, string newStatus);
        Task<bool> CancelAsync(int consultationId);
        Task<PagedResult<Consultation>> GetUpcomingForPatientAsync(int patientId, int pageNumber, int pageSize);
        Task<PagedResult<Consultation>> GetTodayForDoctorAsync(int doctorId, int pageNumber, int pageSize);
    }
}