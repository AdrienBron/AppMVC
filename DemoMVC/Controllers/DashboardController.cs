using DemoMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _dashboardService.GetHomeAsync();
            return View(model);
        }

        public async Task<IActionResult> Patients(string? search)
        {
            var model = await _dashboardService.GetPatientsAsync(search);
            return View(model);
        }

        public async Task<IActionResult> Doctors(string? search)
        {
            var model = await _dashboardService.GetDoctorsAsync(search);
            return View(model);
        }

        public async Task<IActionResult> Patient(int id)
        {
            var model = await _dashboardService.GetPatientDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        public async Task<IActionResult> Doctor(int id)
        {
            var model = await _dashboardService.GetDoctorPlanningAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        public async Task<IActionResult> Departments()
        {
            var model = await _dashboardService.GetDepartmentStatisticsAsync();
            return View(model);
        }
    }
}