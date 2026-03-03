using DemoMVC.Data.Entities;
using DemoMVC.Models.Requests;

namespace DemoMVC.Services
{
    public interface IPatientManagementService
    {
        Task<Patient> CreateAsync(CreatePatientRequest request);
    }
}