using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class Consultation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }

        public Doctor? Doctor { get; set; }

        [Required]
        public DateTime ConsultationDate { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Planned";

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}