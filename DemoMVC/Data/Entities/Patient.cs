using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Data.Entities
{
    public class Patient : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string MedicalRecordNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Address Address { get; set; } = new();

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public Guid ConcurrencyToken { get; set; } = Guid.NewGuid();

        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth >= DateTime.Today)
            {
                yield return new ValidationResult(
                    "La date de naissance doit être dans le passé.",
                    new[] { nameof(DateOfBirth) });
            }
        }
    }
}