namespace DemoMVC.Models.ViewModels
{
    public class DashboardHomeViewModel
    {
        public int PatientsCount { get; set; }
        public int DoctorsCount { get; set; }
        public int DepartmentsCount { get; set; }
        public int UpcomingConsultationsCount { get; set; }

        public List<DashboardPatientItemViewModel> RecentPatients { get; set; } = new();
        public List<DashboardDoctorItemViewModel> Doctors { get; set; } = new();
    }

    public class DashboardPatientItemViewModel
    {
        public int Id { get; set; }
        public string MedicalRecordNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class DashboardDoctorItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
    }
}