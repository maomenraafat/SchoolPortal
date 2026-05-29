using Microsoft.EntityFrameworkCore;
using SchoolPortal.GradesMvc.Data;
using SchoolPortal.GradesMvc.Models;

namespace SchoolPortal.GradesMvc.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly ApplicationDbContext _context;

    public GradeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Grade>> GetAllAsync()
    {
        return await _context.Grades
            .AsNoTracking()
            .OrderByDescending(grade => grade.GradeDate)
            .ThenBy(grade => grade.CourseName)
            .ToListAsync();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        return await _context.Grades
            .FirstOrDefaultAsync(grade => grade.Id == id);
    }

    public async Task AddAsync(Grade grade)
    {
        await _context.Grades.AddAsync(grade);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Grade grade)
    {
        _context.Grades.Update(grade);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Grade grade)
    {
        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync();
    }
}