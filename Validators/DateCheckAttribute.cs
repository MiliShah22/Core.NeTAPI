using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Validators
{
    public class DateCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var date = (DateTime?)value;
            if (date < DateTime.Now)
                return new ValidationResult("Admission date must be in the future.");
            return ValidationResult.Success;
        }
        
        
    }   
}