using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class AdministrativeStaff : HospitalStaff
    {
        [Required]
        [StringLength(100)]
        public string Function { get; set; } = string.Empty;
    }
}