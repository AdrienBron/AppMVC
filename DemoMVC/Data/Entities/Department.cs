using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public Address ContactAddress { get; set; } = new();

        public int? HeadDoctorId { get; set; }
        public Doctor? HeadDoctor { get; set; }

        public int? ParentDepartmentId { get; set; }
        public Department? ParentDepartment { get; set; }

        public ICollection<Department> SubDepartments { get; set; } = new List<Department>();

        public ICollection<HospitalStaff> StaffMembers { get; set; } = new List<HospitalStaff>();
    }
}