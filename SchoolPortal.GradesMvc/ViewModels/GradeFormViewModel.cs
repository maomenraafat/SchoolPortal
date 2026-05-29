using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolPortal.GradesMvc.ViewModels;

public class GradeFormViewModel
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

    public IReadOnlyList<SelectListItem> StudentOptions { get; set; } = new List<SelectListItem>();
}