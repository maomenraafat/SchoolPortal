using Microsoft.EntityFrameworkCore;
using SchoolPortal.StudentsMvc.Data;
using SchoolPortal.StudentsMvc.Models;

namespace SchoolPortal.StudentsMvc.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .FirstOrDefaultAsync(student => student.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludedStudentId = null)
    {
        var normalizedEmail = email.Trim().ToLower();

        return await _context.Students
            .AnyAsync(student =>
                student.Email.ToLower() == normalizedEmail &&
                (!excludedStudentId.HasValue || student.Id != excludedStudentId.Value));
    }

    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Student student)
    {
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
    }
}