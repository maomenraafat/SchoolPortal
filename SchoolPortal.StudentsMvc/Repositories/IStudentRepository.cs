using SchoolPortal.StudentsMvc.Models;

namespace SchoolPortal.StudentsMvc.Repositories;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludedStudentId = null);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(Student student);
}