using Microsoft.EntityFrameworkCore;
using SchoolPortal.GradesMvc.Models;

namespace SchoolPortal.GradesMvc.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(grade => grade.Id);

            entity.Property(grade => grade.StudentId)
                .IsRequired();

            entity.Property(grade => grade.CourseName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(grade => grade.Score)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            entity.Property(grade => grade.GradeDate)
                .IsRequired();

            entity.Property(grade => grade.Notes)
                .HasMaxLength(500);

            entity.HasIndex(grade => grade.StudentId);
        });
    }
}