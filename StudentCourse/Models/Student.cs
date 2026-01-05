using System.ComponentModel.DataAnnotations;

namespace StudentCourse.Models;

public class Student
{
    public int Id { get; set; }
    [Required]
    [MaxLength(256)]
    public string UserName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    [Required]
    [MaxLength(256)]
    public string FullName { get; set; }
    public ICollection<CourseStudent> StudentCourses { get; set; }
}
