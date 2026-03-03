using DemoMVC.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ApplicationDbContext _context;

        public PatientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Patient?> GetByMedicalRecordNumberAsync(string medicalRecordNumber)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.MedicalRecordNumber == medicalRecordNumber);
        }

        public async Task<bool> ExistsByMedicalRecordNumberAsync(string medicalRecordNumber)
        {
            return await _context.Patients
                .AnyAsync(p => p.MedicalRecordNumber == medicalRecordNumber);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Patients
                .AnyAsync(p => p.Email == email);
        }

        public async Task AddAsync(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
        }
    }
}