using DemoMVC.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data.Repositories
{
    public class ConsultationRepository : IConsultationRepository
    {
        private readonly ApplicationDbContext _context;

        public ConsultationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsConflictAsync(int patientId, int doctorId, DateTime consultationDate)
        {
            return await _context.Consultations.AnyAsync(c =>
                c.PatientId == patientId &&
                c.DoctorId == doctorId &&
                c.ConsultationDate == consultationDate);
        }

        public async Task AddAsync(Consultation consultation)
        {
            await _context.Consultations.AddAsync(consultation);
        }
    }
}