using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace modelsBinding.CustomValidators
{
    public class DateRangeValidatorAttribute : ValidationAttribute
    {
        public string OtherPropertyName { get; set; }

        public DateRangeValidatorAttribute(string otherPropertyName)
        {
            OtherPropertyName = otherPropertyName;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            PropertyInfo? otherProperty = validationContext.ObjectType.GetProperty(OtherPropertyName);

            if (otherProperty == null)
            {
                return new ValidationResult($"Unknown property: {OtherPropertyName}");
            }

            object? otherValue = otherProperty.GetValue(validationContext.ObjectInstance);

            if (value == null || otherValue == null)
            {
                return ValidationResult.Success;
            }

            DateTime currentDate = Convert.ToDateTime(value);
            DateTime compareDate = Convert.ToDateTime(otherValue);

            if (compareDate > currentDate)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"{validationContext.MemberName} must be greater than or equal to {OtherPropertyName}"
                );
            }

            return ValidationResult.Success;
        }
    }
}