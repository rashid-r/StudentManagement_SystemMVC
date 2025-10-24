using System.ComponentModel.DataAnnotations;

namespace StudentManagement_SystemMVC.Models;

public class Student
{
    [Key]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DOB { get; set; }

    public string Class { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true; 
}