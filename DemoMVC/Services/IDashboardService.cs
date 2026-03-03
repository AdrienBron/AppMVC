using DemoMVC.Models.ViewModels;

namespace DemoMVC.Services
{
    public interface IDashboardService
    {
        Task<DashboardHomeViewModel> GetHomeAsync();
        Task<PatientListPageViewModel> GetPatientsAsync(string? search);
        Task<DoctorListPageViewModel> GetDoctorsAsync(string? search);

        Task<PatientDetailsViewModel?> GetPatientDetailsAsync(int patientId);
        Task<DoctorPlanningViewModel?> GetDoctorPlanningAsync(int doctorId);
        Task<List<DepartmentStatisticsViewModel>> GetDepartmentStatisticsAsync();
    }
}