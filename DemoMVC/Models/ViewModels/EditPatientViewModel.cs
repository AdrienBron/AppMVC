using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models.ViewModels
{
    public class EditPatientViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Numéro de dossier")]
        public string MedicalRecordNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Rue")]
        public string Street { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Ville")]
        public string City { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Code postal")]
        public string PostalCode { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Pays")]
        public string Country { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Téléphone")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public Guid ConcurrencyToken { get; set; }
    }
}