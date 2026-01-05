using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace StudentCourse.Models;

public class Course
{
    public int Id { get; set; }
    [Required]
    [MaxLength(256)]
    public string Name { get; set; }
    public string Description { get; set; }
    [Required]
    [Precision(10,2)]
    public decimal Price { get; set; }
    public ICollection<CourseImage> CourseImages { get; set; }
    public ICollection<CourseStudent> StudentCourses { get; set; }
}
