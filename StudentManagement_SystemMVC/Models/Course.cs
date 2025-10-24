using System.ComponentModel.DataAnnotations;

namespace StudentManagement_SystemMVC.Models;

public class Course
{
    [Key]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters.")]
    public string CourseName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
    public int Credits { get; set; }

    public bool IsActive { get; set; } = true; 
}