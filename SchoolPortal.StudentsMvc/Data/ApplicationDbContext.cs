using Microsoft.EntityFrameworkCore;
using SchoolPortal.StudentsMvc.Models;

namespace SchoolPortal.StudentsMvc.Data;

public class ApplicationDbContext :DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);

            entity.Property(student => student.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(student => student.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(student => student.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(student => student.Email)
                .IsUnique();

            entity.Property(student => student.DateOfBirth)
                .IsRequired();

            entity.Property(student => student.EnrollmentDate)
                .IsRequired();
        });
    }
}