using System.ComponentModel.DataAnnotations;

namespace SchoolPortal.GradesMvc.Models;

public class Grade
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Course Name")]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    [Range(0, 100)]
    public decimal Score { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Grade Date")]
    public DateTime GradeDate { get; set; } = DateTime.UtcNow;

    [StringLength(500)]
    public string? Notes { get; set; }
}