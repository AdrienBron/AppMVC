namespace DemoMVC.Models.ViewModels
{
    public class PatientDetailsViewModel
    {
        public int Id { get; set; }
        public string MedicalRecordNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<PatientConsultationItemViewModel> Consultations { get; set; } = new();
    }

    public class PatientConsultationItemViewModel
    {
        public int ConsultationId { get; set; }
        public DateTime ConsultationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string DoctorFullName { get; set; } = string.Empty;
        public string DoctorSpecialty { get; set; } = string.Empty;
    }
}