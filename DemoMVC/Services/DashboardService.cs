using DemoMVC.Data;
using DemoMVC.Data.Entities;
using DemoMVC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardHomeViewModel> GetHomeAsync()
        {
            var now = DateTime.Now;

            return new DashboardHomeViewModel
            {
                PatientsCount = await _context.Patients.AsNoTracking().CountAsync(),
                DoctorsCount = await _context.Doctors.AsNoTracking().CountAsync(),
                DepartmentsCount = await _context.Departments.AsNoTracking().CountAsync(),
                UpcomingConsultationsCount = await _context.Consultations
                    .AsNoTracking()
                    .CountAsync(c => c.ConsultationDate >= now && c.Status == "Planned"),

                RecentPatients = await _context.Patients
                    .AsNoTracking()
                    .OrderByDescending(p => p.Id)
                    .Take(5)
                    .Select(p => new DashboardPatientItemViewModel
                    {
                        Id = p.Id,
                        MedicalRecordNumber = p.MedicalRecordNumber,
                        FullName = p.FirstName + " " + p.LastName,
                        Email = p.Email
                    })
                    .ToListAsync(),

                Doctors = await _context.Doctors
                    .AsNoTracking()
                    .Include(d => d.Department)
                    .OrderBy(d => d.LastName)
                    .ThenBy(d => d.FirstName)
                    .Take(5)
                    .Select(d => new DashboardDoctorItemViewModel
                    {
                        Id = d.Id,
                        FullName = d.FirstName + " " + d.LastName,
                        Specialty = d.Specialty,
                        DepartmentName = d.Department != null ? d.Department.Name : ""
                    })
                    .ToListAsync()
            };
        }

        public async Task<PatientListPageViewModel> GetPatientsAsync(string? search)
        {
            var query = _context.Patients
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.FirstName.Contains(search) ||
                    p.LastName.Contains(search) ||
                    p.MedicalRecordNumber.Contains(search));
            }

            var patients = await query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new PatientListItemViewModel
                {
                    Id = p.Id,
                    MedicalRecordNumber = p.MedicalRecordNumber,
                    FullName = p.FirstName + " " + p.LastName,
                    City = p.Address.City,
                    Email = p.Email,
                    ConsultationsCount = p.Consultations.Count
                })
                .ToListAsync();

            return new PatientListPageViewModel
            {
                Search = search,
                Patients = patients
            };
        }

        public async Task<DoctorListPageViewModel> GetDoctorsAsync(string? search)
        {
            var now = DateTime.Now;

            var query = _context.Doctors
                .AsNoTracking()
                .Include(d => d.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d =>
                    d.FirstName.Contains(search) ||
                    d.LastName.Contains(search) ||
                    d.Specialty.Contains(search) ||
                    (d.Department != null && d.Department.Name.Contains(search)));
            }

            var doctors = await query
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .Select(d => new DoctorListItemViewModel
                {
                    Id = d.Id,
                    FullName = d.FirstName + " " + d.LastName,
                    Specialty = d.Specialty,
                    DepartmentName = d.Department != null ? d.Department.Name : "",
                    UpcomingConsultationsCount = d.Consultations.Count(c =>
                        c.ConsultationDate >= now && c.Status == "Planned")
                })
                .ToListAsync();

            return new DoctorListPageViewModel
            {
                Search = search,
                Doctors = doctors
            };
        }

        public async Task<PatientDetailsViewModel?> GetPatientDetailsAsync(int patientId)
        {
            var patient = await _context.Patients
                .AsNoTracking()
                .Include(p => p.Consultations)
                    .ThenInclude(c => c.Doctor)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
                return null;

            return new PatientDetailsViewModel
            {
                Id = patient.Id,
                MedicalRecordNumber = patient.MedicalRecordNumber,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth,
                Address = $"{patient.Address.Street}, {patient.Address.PostalCode} {patient.Address.City}, {patient.Address.Country}",
                PhoneNumber = patient.PhoneNumber,
                Email = patient.Email,
                Consultations = patient.Consultations
                    .OrderByDescending(c => c.ConsultationDate)
                    .Select(c => new PatientConsultationItemViewModel
                    {
                        ConsultationId = c.Id,
                        ConsultationDate = c.ConsultationDate,
                        Status = c.Status,
                        Notes = c.Notes,
                        DoctorFullName = c.Doctor != null
                            ? $"{c.Doctor.FirstName} {c.Doctor.LastName}"
                            : "",
                        DoctorSpecialty = c.Doctor?.Specialty ?? ""
                    })
                    .ToList()
            };
        }

        public async Task<DoctorPlanningViewModel?> GetDoctorPlanningAsync(int doctorId)
        {
            var now = DateTime.Now;

            var doctor = await _context.Doctors
                .AsNoTracking()
                .Include(d => d.Department)
                .Include(d => d.Consultations.Where(c => c.ConsultationDate >= now && c.Status != "Cancelled"))
                    .ThenInclude(c => c.Patient)
                .FirstOrDefaultAsync(d => d.Id == doctorId);

            if (doctor == null)
                return null;

            return new DoctorPlanningViewModel
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Specialty = doctor.Specialty,
                LicenseNumber = doctor.LicenseNumber,
                DepartmentName = doctor.Department?.Name ?? "",
                DepartmentLocation = doctor.Department?.Location ?? "",
                UpcomingConsultations = doctor.Consultations
                    .OrderBy(c => c.ConsultationDate)
                    .Select(c => new DoctorPlanningConsultationItemViewModel
                    {
                        ConsultationId = c.Id,
                        ConsultationDate = c.ConsultationDate,
                        Status = c.Status,
                        PatientFullName = c.Patient != null
                            ? $"{c.Patient.FirstName} {c.Patient.LastName}"
                            : "",
                        PatientMedicalRecordNumber = c.Patient?.MedicalRecordNumber ?? ""
                    })
                    .ToList()
            };
        }

        public async Task<List<DepartmentStatisticsViewModel>> GetDepartmentStatisticsAsync()
        {
            return await _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentStatisticsViewModel
                {
                    DepartmentId = d.Id,
                    DepartmentName = d.Name,
                    Location = d.Location,
                    DoctorsCount = d.StaffMembers.OfType<Doctor>().Count(),
                    ConsultationsCount = d.StaffMembers
                        .OfType<Doctor>()
                        .SelectMany(doc => doc.Consultations)
                        .Count()
                })
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
        }
    }
}