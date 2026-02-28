using System.ComponentModel.DataAnnotations;

namespace form.Models;

// Simple validation for image files
public class ImageValidationAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return ValidationResult.Success!;

        var file = value as IFormFile;
        if (file == null || file.Length == 0) return ValidationResult.Success!;

        // Check extension (JPG only)
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".jpg" && extension != ".jpeg")
            return new ValidationResult("Only JPG/JPEG images allowed");

        // Check size (max 2MB)
        if (file.Length > 2 * 1024 * 1024)
            return new ValidationResult("Image must be less than 2MB");

        return ValidationResult.Success!;
    }
}
