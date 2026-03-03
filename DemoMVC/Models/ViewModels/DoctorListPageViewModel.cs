namespace DemoMVC.Models.ViewModels
{
    public class DoctorListPageViewModel
    {
        public string? Search { get; set; }
        public List<DoctorListItemViewModel> Doctors { get; set; } = new();
    }

    public class DoctorListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int UpcomingConsultationsCount { get; set; }
    }
}