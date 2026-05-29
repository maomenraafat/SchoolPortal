using SchoolPortal.StudentsMvc.Models;

namespace SchoolPortal.StudentsMvc.Services;

public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<StudentOperationResult> CreateStudentAsync(Student student);
    Task<StudentOperationResult> UpdateStudentAsync(Student student);
    Task<StudentOperationResult> DeleteStudentAsync(int id);
}