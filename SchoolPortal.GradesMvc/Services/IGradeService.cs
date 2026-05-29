using SchoolPortal.GradesMvc.Models;

namespace SchoolPortal.GradesMvc.Services;


public interface IGradeService
{
    Task<IReadOnlyList<Grade>> GetAllGradesAsync();
    Task<Grade?> GetGradeByIdAsync(int id);
    Task<GradeOperationResult> CreateGradeAsync(Grade grade);
    Task<GradeOperationResult> UpdateGradeAsync(Grade grade);
    Task<GradeOperationResult> DeleteGradeAsync(int id);
}