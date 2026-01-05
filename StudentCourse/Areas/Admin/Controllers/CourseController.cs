using Microsoft.AspNetCore.Mvc;
using StudentCourse.Context;

namespace StudentCourse.Areas.Admin.Controllers;
[Area("Admin")]

public class CourseController(AppDbContext _context) : Controller
{
    public IActionResult Index()
    {
        var courses = _context.Courses.ToList();
        return View(courses);
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Course course) 
    {
        if (ModelState.IsValid)
        {
            
            return View(course);
        }

        _context.Courses.Add(course);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    } 
}
