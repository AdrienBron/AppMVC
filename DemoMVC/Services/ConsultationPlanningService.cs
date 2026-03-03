using DemoMVC.Data.Entities;
using DemoMVC.Data.Repositories;
using DemoMVC.Models.Requests;

namespace DemoMVC.Services
{
    public class ConsultationPlanningService : IConsultationPlanningService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IConsultationRepository _consultationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ConsultationPlanningService(
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository,
            IConsultationRepository consultationRepository,
            IUnitOfWork unitOfWork)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _consultationRepository = consultationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Consultation> ScheduleAsync(ScheduleConsultationRequest request)
        {
            var patient = await _patientRepository.GetByIdAsync(request.PatientId);
            if (patient == null)
                throw new InvalidOperationException("Patient introuvable.");

            var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId);
            if (doctor == null)
                throw new InvalidOperationException("Médecin introuvable.");

            var conflict = await _consultationRepository.ExistsConflictAsync(
                request.PatientId,
                request.DoctorId,
                request.ConsultationDate);

            if (conflict)
                throw new InvalidOperationException("Une consultation identique existe déjà.");

            var consultation = new Consultation
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                ConsultationDate = request.ConsultationDate,
                Status = "Planned",
                Notes = request.Notes
            };

            await _consultationRepository.AddAsync(consultation);
            await _unitOfWork.SaveChangesAsync();

            return consultation;
        }
    }
}