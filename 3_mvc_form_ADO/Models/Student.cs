using System.ComponentModel.DataAnnotations;

namespace form.Models;

public class Student
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
    [Display(Name = "Full Name")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [Display(Name = "Email Address")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "Course is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Course must be between 2 and 100 characters")]
    [Display(Name = "Course")]
    public string Course { get; set; }
    
    [Required(ErrorMessage = "Age is required")]
    [Range(18, 100, ErrorMessage = "Age must be between 18 and 100")]
    [Display(Name = "Age")]
    public int Age { get; set; }
}
