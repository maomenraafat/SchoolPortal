using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolPortal.GradesMvc.Clients;
using SchoolPortal.GradesMvc.Models;
using SchoolPortal.GradesMvc.Services;
using SchoolPortal.GradesMvc.ViewModels;

namespace SchoolPortal.GradesMvc.Controllers;

public class GradesController : Controller
{
    private readonly IGradeService _gradeService;
    private readonly IStudentsClient _studentsClient;

    public GradesController(IGradeService gradeService, IStudentsClient studentsClient)
    {
        _gradeService = gradeService;
        _studentsClient = studentsClient;
    }

    // GET: /Grades
    public async Task<IActionResult> Index()
    {
        var grades = await _gradeService.GetAllGradesAsync();
        var students = await _studentsClient.GetAllStudentsAsync();

        if (!students.Any() && grades.Any())
        {
            ViewBag.StudentsWarning = "Students service is unavailable. Showing Student IDs instead of names.";
        }

        var studentLookup = students.ToDictionary(
            student => student.Id,
            student => student.FullName);

        var viewModels = grades.Select(grade =>
        {
            var hasStudentName = studentLookup.TryGetValue(grade.StudentId, out var studentFullName);

            return new GradeViewModel
            {
                GradeId = grade.Id,
                StudentId = grade.StudentId,
                StudentFullName = hasStudentName ? studentFullName! : $"Student #{grade.StudentId}",
                IsStudentNameAvailable = hasStudentName,
                CourseName = grade.CourseName,
                Score = grade.Score,
                GradeDate = grade.GradeDate,
                Notes = grade.Notes
            };
        }).ToList();

        return View(viewModels);
    }

    // GET: /Grades/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var grade = await _gradeService.GetGradeByIdAsync(id);

        if (grade is null)
        {
            return NotFound();
        }

        var viewModel = await BuildGradeViewModelAsync(grade);

        return View(viewModel);
    }

    // GET: /Grades/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new GradeFormViewModel
        {
            GradeDate = DateTime.UtcNow,
            StudentOptions = await BuildStudentOptionsAsync()
        };

        if (!viewModel.StudentOptions.Any())
        {
            ViewBag.StudentsWarning = "Students service is unavailable. You must start StudentsMvc before adding grades.";
        }

        return View(viewModel);
    }

    // POST: /Grades/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GradeFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.StudentOptions = await BuildStudentOptionsAsync(viewModel.StudentId);
            return View(viewModel);
        }

        var grade = new Grade()
        {
            StudentId = viewModel.StudentId,
            CourseName = viewModel.CourseName,
            Score = viewModel.Score,
            GradeDate = viewModel.GradeDate,
            Notes = viewModel.Notes
        };

        var result = await _gradeService.CreateGradeAsync(grade);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create grade.");
            viewModel.StudentOptions = await BuildStudentOptionsAsync(viewModel.StudentId);
            return View(viewModel);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Grades/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var grade = await _gradeService.GetGradeByIdAsync(id);

        if (grade is null)
        {
            return NotFound();
        }

        var viewModel = new GradeFormViewModel
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            CourseName = grade.CourseName,
            Score = grade.Score,
            GradeDate = grade.GradeDate,
            Notes = grade.Notes,
            StudentOptions = await BuildStudentOptionsAsync(grade.StudentId)
        };

        if (!viewModel.StudentOptions.Any())
        {
            ViewBag.StudentsWarning = "Students service is unavailable. Student dropdown could not be loaded.";
        }

        return View(viewModel);
    }

    // POST: /Grades/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GradeFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            viewModel.StudentOptions = await BuildStudentOptionsAsync(viewModel.StudentId);
            return View(viewModel);
        }

        var grade = new Grade
        {
            Id = viewModel.Id,
            StudentId = viewModel.StudentId,
            CourseName = viewModel.CourseName,
            Score = viewModel.Score,
            GradeDate = viewModel.GradeDate,
            Notes = viewModel.Notes
        };

        var result = await _gradeService.UpdateGradeAsync(grade);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update grade.");
            viewModel.StudentOptions = await BuildStudentOptionsAsync(viewModel.StudentId);
            return View(viewModel);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Grades/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var grade = await _gradeService.GetGradeByIdAsync(id);

        if (grade is null)
        {
            return NotFound();
        }

        var viewModel = await BuildGradeViewModelAsync(grade);

        return View(viewModel);
    }

    // POST: /Grades/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _gradeService.DeleteGradeAsync(id);

        if (!result.Succeeded)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<GradeViewModel> BuildGradeViewModelAsync(Grade grade)
    {
        var student = await _studentsClient.GetStudentByIdAsync(grade.StudentId);

        return new GradeViewModel()
        {
            GradeId = grade.Id,
            StudentId = grade.StudentId,
            StudentFullName = student is not null ? student.FullName : $"Student #{grade.StudentId}",
            IsStudentNameAvailable = student is not null,
            CourseName = grade.CourseName,
            Score = grade.Score,
            GradeDate = grade.GradeDate,
            Notes = grade.Notes
        };
    }

    private async Task<IReadOnlyList<SelectListItem>> BuildStudentOptionsAsync(int? selectedStudentId = null)
    {
        var students = await _studentsClient.GetAllStudentsAsync();

        var options = students
            .Select(student => new SelectListItem
            {
                Value = student.Id.ToString(),
                Text = student.FullName,
                Selected = selectedStudentId.HasValue && student.Id == selectedStudentId.Value
            })
            .ToList();

        if (selectedStudentId.HasValue &&
            selectedStudentId.Value > 0 &&
            options.All(option => option.Value != selectedStudentId.Value.ToString()))
        {
            options.Add(new SelectListItem()
            {
                Value = selectedStudentId.Value.ToString(),
                Text = $"Student #{selectedStudentId.Value} (name unavailable)",
                Selected = true
            });
        }

        return options;
    }
}