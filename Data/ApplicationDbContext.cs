using Microsoft.EntityFrameworkCore;
using StudentManagement.Api.Models;

namespace StudentManagement.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique constraints
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();

        // Relationships
        modelBuilder.Entity<Branch>()
            .HasOne(b => b.Course)
            .WithMany(c => c.Branches)
            .HasForeignKey(b => b.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Course)
            .WithMany()
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Branch)
            .WithMany(b => b.Students)
            .HasForeignKey(s => s.BranchId)
            .OnDelete(DeleteBehavior.NoAction);

        // Seed basic data
        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, CourseName = "B.Tech" },
            new Course { CourseId = 2, CourseName = "BCA" }
        );

        modelBuilder.Entity<Branch>().HasData(
            new Branch { BranchId = 1, BranchName = "Computer Science", CourseId = 1 },
            new Branch { BranchId = 2, BranchName = "Electronics", CourseId = 1 },
            new Branch { BranchId = 3, BranchName = "General", CourseId = 2 }
        );
    }
}
