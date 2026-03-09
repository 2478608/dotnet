using System.ComponentModel.DataAnnotations;

namespace modelsBinding.Models
{
    public class Person2 : IValidatableObject
    {
        [Required(ErrorMessage = "{0} name cant be empty or null")]
        [Display(Name = "Person name")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "{0} should be between {2} and {1} characters long")]
        public string? PersonName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }

        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }

        [Range(0, 999.9, ErrorMessage = "{0} should be between ${1} and {2}")]
        public double? Price { get; set; }

        // Removed custom attributes — we'll validate these in Validate()
        public DateTime? DateOfBirth { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            const int MinYear = 2005;

            // 1) Minimum year validation for DateOfBirth (if provided)
            if (DateOfBirth.HasValue && DateOfBirth.Value.Year < MinYear)
            {
                yield return new ValidationResult(
                    $"date of birth should not be older than {MinYear}",
                    new[] { nameof(DateOfBirth) });
            }

            // 2) Cross-property date range (FromDate <= ToDate) when both provided
            if (FromDate.HasValue && ToDate.HasValue && FromDate.Value > ToDate.Value)
            {
                // Attach error to both fields so UI can show it appropriately
                yield return new ValidationResult(
                    "from date should be older than or equal to ToDate",
                    new[] { nameof(FromDate), nameof(ToDate) });
            }

            // 3) (Optional) Password and ConfirmPassword match
            if (!string.IsNullOrWhiteSpace(Password) || !string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
                {
                    yield return new ValidationResult(
                        "Password and Confirm Password must match",
                        new[] { nameof(Password), nameof(ConfirmPassword) });
                }
            }
        }

        public override string ToString()
        {
            return $"{PersonName} {Email} {Phone} {Password} {ConfirmPassword} {Price}";
        }
    }
}