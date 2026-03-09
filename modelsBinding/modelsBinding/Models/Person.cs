using modelsBinding.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace modelsBinding.Models
{
    public class Person
    {
        [Required(ErrorMessage = "{0} cannot be empty or null")]
        [Display(Name = "Person name")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "{0} should be between {2} and {1} characters long")]
        public string? PersonName { get; set; }




        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }




        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }




        [Required]
        public string? Password { get; set; }




        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }




        [Range(0, 999.9, ErrorMessage = "{0} should be between ${1} and ${2}")]
        public double? Price { get; set; }




        [MinimumYearValidation(2005, ErrorMessage = "Year must be >= 2005")]
        public DateTime? DateOfBirth { get; set; }




        [DateRangeValidator("ToDate", ErrorMessage = "FromDate must be before or equal to ToDate")]
        public DateTime? FromDate { get; set; }




        [DateRangeValidator("FromDate", ErrorMessage = "ToDate must be after or equal to FromDate")]
        public DateTime? ToDate { get; set; }




        public override string ToString()
        {
            return $"{PersonName} {Email} {Phone} {Password} {ConfirmPassword} {Price}";
        }
    }
}