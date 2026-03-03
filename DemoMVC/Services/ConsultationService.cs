using DemoMVC.Data;
using DemoMVC.Data.Entities;
using DemoMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Services
{
    public class ConsultationService : IConsultationService
    {
        private readonly ApplicationDbContext _context;

        public ConsultationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Consultation> ScheduleAsync(Consultation consultation)
        {
            bool exists = await _context.Consultations.AnyAsync(c =>
                c.PatientId == consultation.PatientId &&
                c.DoctorId == consultation.DoctorId &&
                c.ConsultationDate == consultation.ConsultationDate);

            if (exists)
            {
                throw new InvalidOperationException(
                    "Une consultation existe déjà pour ce patient avec ce médecin à cette date.");
            }

            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync();
            return consultation;
        }

        public async Task<bool> UpdateStatusAsync(int consultationId, string newStatus)
        {
            var consultation = await _context.Consultations.FindAsync(consultationId);
            if (consultation == null)
            {
                return false;
            }

            consultation.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelAsync(int consultationId)
        {
            var consultation = await _context.Consultations.FindAsync(consultationId);
            if (consultation == null)
            {
                return false;
            }

            consultation.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<Consultation>> GetUpcomingForPatientAsync(int patientId, int pageNumber, int pageSize)
        {
            DateTime now = DateTime.Now;

            IQueryable<Consultation> query = _context.Consultations
                .AsNoTracking()
                .Where(c => c.PatientId == patientId && c.ConsultationDate >= now)
                .Include(c => c.Doctor)
                .OrderBy(c => c.ConsultationDate);

            int totalCount = await query.CountAsync();

            List<Consultation> items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Consultation>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<Consultation>> GetTodayForDoctorAsync(int doctorId, int pageNumber, int pageSize)
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            IQueryable<Consultation> query = _context.Consultations
                .AsNoTracking()
                .Where(c => c.DoctorId == doctorId &&
                            c.ConsultationDate >= today &&
                            c.ConsultationDate < tomorrow)
                .Include(c => c.Patient)
                .OrderBy(c => c.ConsultationDate);

            int totalCount = await query.CountAsync();

            List<Consultation> items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Consultation>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}