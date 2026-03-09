using System.ComponentModel.DataAnnotations;

namespace modelsBinding.CustomValidators
{
    public class MinimumYearValidationAttribute : ValidationAttribute
    {
        public int MinimumYear { get; set; }

        public MinimumYearValidationAttribute(int year)
        {
            MinimumYear = year;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            DateTime date = (DateTime)value;

            if (date.Year >= MinimumYear)
                return ValidationResult.Success;

            return new ValidationResult(
                ErrorMessage ?? $"Year must be greater than or equal to {MinimumYear}"
            );
        }
    }
}