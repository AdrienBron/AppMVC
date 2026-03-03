using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class Doctor : HospitalStaff
    {
        [Required]
        [StringLength(100)]
        public string Specialty { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    }
}