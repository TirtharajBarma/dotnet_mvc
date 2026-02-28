
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace form.Models;
public class Student
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Date of Birth is required")]
    [DataType(DataType.Date)]
    [AgeValidation(18)]
    public string Dob { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Pin Code is required")]
    [Range(100000, 999999, ErrorMessage = "Pin Code must be exactly 6 digits")]
    public int PinCode { get; set; }
    
    [StringLength(255, ErrorMessage = "Address cannot exceed 255 characters")]
    public string? Address { get; set; }
    
    [Required(ErrorMessage = "Gender is required")]
    public string? Gender { get; set; }
    
    [Required(ErrorMessage = "Subject 1 marks is required")]
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
    public int M1 { get; set; }
    
    [Required(ErrorMessage = "Subject 2 marks is required")]
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
    public int M2 { get; set; }
    
    [Required(ErrorMessage = "Subject 3 marks is required")]
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
    public int M3 { get; set; }
    
    [Required(ErrorMessage = "Subject 4 marks is required")]
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
    public int M4 { get; set; }
    
    public string? Grade { get; set; }
    
    [Required(ErrorMessage = "Phone Number is required")]
    [Range(1000000000, 9999999999, ErrorMessage = "Phone Number must be exactly 10 digits")]
    public long PhoneNo { get; set; }
    
    [Required(ErrorMessage = "Department is required")]
    public string? Department { get; set; }
    
    // Photo filename stored in database
    public string? Photo { get; set; }
    
    // File upload (not saved to database)
    [NotMapped]
    [ImageValidation]
    public IFormFile? PhotoFile { get; set; }
}