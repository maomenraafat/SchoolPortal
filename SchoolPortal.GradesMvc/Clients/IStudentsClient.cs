using SchoolPortal.GradesMvc.Dtos;

namespace SchoolPortal.GradesMvc.Clients;

public interface IStudentsClient
{
    Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync();
    Task<StudentDto?> GetStudentByIdAsync(int id);
}