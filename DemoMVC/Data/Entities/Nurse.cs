using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class Nurse : HospitalStaff
    {
        [Required]
        [StringLength(100)]
        public string Service { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Grade { get; set; } = string.Empty;
    }
}