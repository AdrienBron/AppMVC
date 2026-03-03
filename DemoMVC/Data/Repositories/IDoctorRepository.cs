using DemoMVC.Data.Entities;

namespace DemoMVC.Data.Repositories
{
    public interface IDoctorRepository
    {
        Task<Doctor?> GetByIdAsync(int id);
    }
}