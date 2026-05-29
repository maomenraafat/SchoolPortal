using Microsoft.AspNetCore.Mvc;
using SchoolPortal.StudentsMvc.Models;
using SchoolPortal.StudentsMvc.Services;

namespace SchoolPortal.StudentsMvc.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET: /Students
    public async Task<IActionResult> Index()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return View(students);
    }

    // GET: /Students/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    // GET: /Students/Create
    public IActionResult Create()
    {
        return View(new Student()
        {
            EnrollmentDate = DateTime.UtcNow
        });
    }

    // POST: /Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        var result = await _studentService.CreateStudentAsync(student);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create student.");
            return View(student);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Students/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    // POST: /Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        var result = await _studentService.UpdateStudentAsync(student);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update student.");
            return View(student);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Students/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    // POST: /Students/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _studentService.DeleteStudentAsync(id);

        if (!result.Succeeded)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Students/GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _studentService.GetAllStudentsAsync();

        var response = students.Select(student => new
        {
            student.Id,
            student.FirstName,
            student.LastName
        });

        return Json(response);
    }

    // GET: /Students/GetById/5
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        var response = new
        {
            student.Id,
            student.FirstName,
            student.LastName
        };

        return Json(response);
    }
}