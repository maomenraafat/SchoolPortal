using SchoolPortal.GradesMvc.Models;
using SchoolPortal.GradesMvc.Repositories;

namespace SchoolPortal.GradesMvc.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepository;

    public GradeService(IGradeRepository gradeRepository)
    {
        _gradeRepository = gradeRepository;
    }

    public async Task<IReadOnlyList<Grade>> GetAllGradesAsync()
    {
        return await _gradeRepository.GetAllAsync();
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _gradeRepository.GetByIdAsync(id);
    }

    public async Task<GradeOperationResult> CreateGradeAsync(Grade grade)
    {
        var validationResult = ValidateGrade(grade);

        if (!validationResult.Succeeded)
        {
            return validationResult;
        }

        NormalizeGrade(grade);

        await _gradeRepository.AddAsync(grade);

        return GradeOperationResult.Success();
    }

    public async Task<GradeOperationResult> UpdateGradeAsync(Grade grade)
    {
        var existingGrade = await _gradeRepository.GetByIdAsync(grade.Id);

        if (existingGrade is null)
        {
            return GradeOperationResult.Failure("Grade was not found.");
        }

        var validationResult = ValidateGrade(grade);

        if (!validationResult.Succeeded)
        {
            return validationResult;
        }

        existingGrade.StudentId = grade.StudentId;
        existingGrade.CourseName = grade.CourseName.Trim();
        existingGrade.Score = grade.Score;
        existingGrade.GradeDate = grade.GradeDate;
        existingGrade.Notes = string.IsNullOrWhiteSpace(grade.Notes)
            ? null
            : grade.Notes.Trim();

        await _gradeRepository.UpdateAsync(existingGrade);

        return GradeOperationResult.Success();
    }

    public async Task<GradeOperationResult> DeleteGradeAsync(int id)
    {
        var existingGrade = await _gradeRepository.GetByIdAsync(id);

        if (existingGrade is null)
        {
            return GradeOperationResult.Failure("Grade was not found.");
        }

        await _gradeRepository.DeleteAsync(existingGrade);

        return GradeOperationResult.Success();
    }

    private static GradeOperationResult ValidateGrade(Grade grade)
    {
        if (grade.StudentId <= 0)
        {
            return GradeOperationResult.Failure("A valid student must be selected.");
        }

        if (string.IsNullOrWhiteSpace(grade.CourseName))
        {
            return GradeOperationResult.Failure("Course name is required.");
        }

        if (grade.Score < 0 || grade.Score > 100)
        {
            return GradeOperationResult.Failure("Score must be between 0 and 100.");
        }

        return GradeOperationResult.Success();
    }

    private static void NormalizeGrade(Grade grade)
    {
        grade.CourseName = grade.CourseName.Trim();

        if (grade.GradeDate == default)
        {
            grade.GradeDate = DateTime.UtcNow;
        }

        grade.Notes = string.IsNullOrWhiteSpace(grade.Notes)
            ? null
            : grade.Notes.Trim();
    }
}