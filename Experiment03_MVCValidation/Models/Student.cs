using System.ComponentModel.DataAnnotations;

namespace Experiment03_MVCValidation.Models
{
    public class Student : IValidatableObject
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "End Date must be greater than Start Date",
                    new[] { nameof(EndDate) });
            }

            var today = DateTime.Today;

            int calculatedAge = today.Year - DateOfBirth.Year;

            if (DateOfBirth.Date > today.AddYears(-calculatedAge))
            {
                calculatedAge--;
            }

            if (Age != calculatedAge)
            {
                yield return new ValidationResult(
                    "Age must match the Date of Birth",
                    new[] { nameof(Age) });
            }
        }
    }
}