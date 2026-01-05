namespace StudentCourse.Context;

using Microsoft.EntityFrameworkCore;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseImage> CourseImages { get; set; }
    public DbSet<CourseStudent> StudentCourses { get; set; }

}
