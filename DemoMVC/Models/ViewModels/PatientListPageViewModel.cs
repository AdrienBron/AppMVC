namespace DemoMVC.Models.ViewModels
{
    public class PatientListPageViewModel
    {
        public string? Search { get; set; }
        public List<PatientListItemViewModel> Patients { get; set; } = new();
    }

    public class PatientListItemViewModel
    {
        public int Id { get; set; }
        public string MedicalRecordNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int ConsultationsCount { get; set; }
    }
}