using SchoolPortal.StudentsMvc.Models;
using SchoolPortal.StudentsMvc.Repositories;

namespace SchoolPortal.StudentsMvc.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IReadOnlyList<Student>> GetAllStudentsAsync()
    {
        return await _studentRepository.GetAllAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _studentRepository.GetByIdAsync(id);
    }

    public async Task<StudentOperationResult> CreateStudentAsync(Student student)
    {
        var emailExists = await _studentRepository.EmailExistsAsync(student.Email);

        if (emailExists)
        {
            return StudentOperationResult.Failure("A student with this email already exists.");
        }

        student.Email = student.Email.Trim().ToLower();
        student.FirstName = student.FirstName.Trim();
        student.LastName = student.LastName.Trim();

        if (student.EnrollmentDate == default)
        {
            student.EnrollmentDate = DateTime.UtcNow;
        }

        await _studentRepository.AddAsync(student);

        return StudentOperationResult.Success();
    }

    public async Task<StudentOperationResult> UpdateStudentAsync(Student student)
    {
        var existingStudent = await _studentRepository.GetByIdAsync(student.Id);

        if (existingStudent is null)
        {
            return StudentOperationResult.Failure("Student was not found.");
        }

        var emailExists = await _studentRepository.EmailExistsAsync(student.Email, student.Id);

        if (emailExists)
        {
            return StudentOperationResult.Failure("Another student with this email already exists.");
        }

        existingStudent.FirstName = student.FirstName.Trim();
        existingStudent.LastName = student.LastName.Trim();
        existingStudent.Email = student.Email.Trim().ToLower();
        existingStudent.DateOfBirth = student.DateOfBirth;
        existingStudent.EnrollmentDate = student.EnrollmentDate;

        await _studentRepository.UpdateAsync(existingStudent);

        return StudentOperationResult.Success();
    }

    public async Task<StudentOperationResult> DeleteStudentAsync(int id)
    {
        var existingStudent = await _studentRepository.GetByIdAsync(id);

        if (existingStudent is null)
        {
            return StudentOperationResult.Failure("Student was not found.");
        }

        await _studentRepository.DeleteAsync(existingStudent);

        return StudentOperationResult.Success();
    }
}