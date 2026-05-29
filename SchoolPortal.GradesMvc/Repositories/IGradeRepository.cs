using SchoolPortal.GradesMvc.Models;

namespace SchoolPortal.GradesMvc.Repositories;

public interface IGradeRepository
{
    Task<IReadOnlyList<Grade>> GetAllAsync();
    Task<Grade?> GetByIdAsync(int id);
    Task AddAsync(Grade grade);
    Task UpdateAsync(Grade grade);
    Task DeleteAsync(Grade grade);
}