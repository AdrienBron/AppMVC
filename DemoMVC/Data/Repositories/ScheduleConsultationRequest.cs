namespace DemoMVC.Models.Requests
{
    public class ScheduleConsultationRequest
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime ConsultationDate { get; set; }
        public string? Notes { get; set; }
    }
}