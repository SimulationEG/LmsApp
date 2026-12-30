using LmsApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace LmsApp.Data;

public class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    public DbSet<Department> Departments { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<Student> Students { get; set; }

    public DbSet<Instructor> Instructors { get; set; }

    public DbSet<Enrollment> Enrollments { get; set; }

    public DbSet<Rating> Ratings { get; set; }

    public DbSet<Role> Roles { get; set; }
}
