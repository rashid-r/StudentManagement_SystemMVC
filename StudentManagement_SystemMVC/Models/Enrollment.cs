using System.ComponentModel.DataAnnotations;

namespace StudentManagement_SystemMVC.Models;

public class Enrollment
{
    [Key]
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }
    public virtual Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = null!;

    [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100.")]
    public double Grade { get; set; }
}