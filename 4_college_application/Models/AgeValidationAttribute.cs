using System.ComponentModel.DataAnnotations;

namespace form.Models;

// Validates that person is at least minimum age
public class AgeValidationAttribute : ValidationAttribute
{
    private readonly int _minimumAge;

    public AgeValidationAttribute(int minimumAge)
    {
        _minimumAge = minimumAge;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return ValidationResult.Success!;

        if (DateTime.TryParse(value.ToString(), out DateTime dob))
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;
            
            // Adjust if birthday hasn't occurred this year
            if (dob.Date > today.AddYears(-age))
                age--;

            if (age < _minimumAge)
                return new ValidationResult($"Age must be at least {_minimumAge} years");
        }

        return ValidationResult.Success!;
    }
}
