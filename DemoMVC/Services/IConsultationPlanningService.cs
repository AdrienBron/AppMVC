using DemoMVC.Data.Entities;
using DemoMVC.Models.Requests;

namespace DemoMVC.Services
{
    public interface IConsultationPlanningService
    {
        Task<Consultation> ScheduleAsync(ScheduleConsultationRequest request);
    }
}