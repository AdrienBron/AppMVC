namespace DemoMVC.Models.ViewModels
{
    public class DoctorPlanningViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentLocation { get; set; } = string.Empty;

        public List<DoctorPlanningConsultationItemViewModel> UpcomingConsultations { get; set; } = new();
    }

    public class DoctorPlanningConsultationItemViewModel
    {
        public int ConsultationId { get; set; }
        public DateTime ConsultationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PatientFullName { get; set; } = string.Empty;
        public string PatientMedicalRecordNumber { get; set; } = string.Empty;
    }
}