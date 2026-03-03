namespace DemoMVC.Models.ViewModels
{
    public class DepartmentStatisticsViewModel
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public int DoctorsCount { get; set; }
        public int ConsultationsCount { get; set; }
    }
}