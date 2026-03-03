using DemoMVC.Data.Entities;
using DemoMVC.Models;
using DemoMVC.Models.ViewModels;


namespace DemoMVC.Services
{
    public interface IPatientService
    {
        Task<Patient> CreateAsync(Patient patient);
        Task<Patient?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Patient patient);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<Patient>> SearchAsync(string? searchTerm, int pageNumber, int pageSize);
        Task<PagedResult<Patient>> GetAlphabeticalAsync(int pageNumber, int pageSize);
        Task<EditPatientViewModel?> GetEditPatientAsync(int id);
        Task<bool> UpdatePatientAsync(EditPatientViewModel model);
    }
}