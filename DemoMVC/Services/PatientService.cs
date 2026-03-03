using DemoMVC.Data;
using DemoMVC.Data.Entities;
using DemoMVC.Models;
using DemoMVC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            var existingPatient = await _context.Patients.FindAsync(patient.Id);
            if (existingPatient == null)
            {
                return false;
            }

            existingPatient.MedicalRecordNumber = patient.MedicalRecordNumber;
            existingPatient.FirstName = patient.FirstName;
            existingPatient.LastName = patient.LastName;
            existingPatient.DateOfBirth = patient.DateOfBirth;
            existingPatient.Address = patient.Address;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            existingPatient.Email = patient.Email;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return false;
            }

            _context.Patients.Remove(patient);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "Impossible de supprimer ce patient car il possède des consultations liées.");
            }
        }

        public async Task<PagedResult<Patient>> SearchAsync(string? searchTerm, int pageNumber, int pageSize)
        {
            IQueryable<Patient> query = _context.Patients.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLower();

                query = query.Where(p =>
                    p.LastName.ToLower().Contains(term) ||
                    p.FirstName.ToLower().Contains(term));
            }

            query = query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName);

            int totalCount = await query.CountAsync();

            List<Patient> items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Patient>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<Patient>> GetAlphabeticalAsync(int pageNumber, int pageSize)
        {
            IQueryable<Patient> query = _context.Patients
                .AsNoTracking()
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName);

            int totalCount = await query.CountAsync();

            List<Patient> items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Patient>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<EditPatientViewModel?> GetEditPatientAsync(int id)
        {
            return await _context.Patients
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new EditPatientViewModel
                {
                    Id = p.Id,
                    MedicalRecordNumber = p.MedicalRecordNumber,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    DateOfBirth = p.DateOfBirth,
                    Street = p.Address.Street,
                    City = p.Address.City,
                    PostalCode = p.Address.PostalCode,
                    Country = p.Address.Country,
                    PhoneNumber = p.PhoneNumber,
                    Email = p.Email,
                    ConcurrencyToken = p.ConcurrencyToken
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdatePatientAsync(EditPatientViewModel model)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == model.Id);

            if (patient == null)
                return false;

            _context.Entry(patient)
                .Property(p => p.ConcurrencyToken)
                .OriginalValue = model.ConcurrencyToken;

            patient.MedicalRecordNumber = model.MedicalRecordNumber;
            patient.FirstName = model.FirstName;
            patient.LastName = model.LastName;
            patient.DateOfBirth = model.DateOfBirth;
            patient.Address = new Address
            {
                Street = model.Street,
                City = model.City,
                PostalCode = model.PostalCode,
                Country = model.Country
            };
            patient.PhoneNumber = model.PhoneNumber;
            patient.Email = model.Email;

            patient.ConcurrencyToken = Guid.NewGuid();

            await _context.SaveChangesAsync();
            return true;
        }
    }
}