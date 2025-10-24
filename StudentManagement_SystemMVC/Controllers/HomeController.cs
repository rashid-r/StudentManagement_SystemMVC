using Microsoft.AspNetCore.Mvc;
using StudentManagement_SystemMVC.Models;
using StudentManagement_SystemMVC.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement_SystemMVC.Controllers;

public class HomeController : Controller
{
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly IGenericRepository<Course> _courseRepo;
    private readonly IGenericRepository<Enrollment> _enrollmentRepo;

    public HomeController(IGenericRepository<Student> studentRepo, IGenericRepository<Course> courseRepo, IGenericRepository<Enrollment> enrollmentRepo)
    {
        _studentRepo = studentRepo;
        _courseRepo = courseRepo;
        _enrollmentRepo = enrollmentRepo;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Dashboard()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin") return Unauthorized();

        var students = await _studentRepo.GetAllAsync();
        var courses = await _courseRepo.GetAllAsync();
        var enrollments = await _enrollmentRepo.GetAllAsync();

        ViewBag.TotalStudents = students.Count();
        ViewBag.TotalCourses = courses.Count();
        ViewBag.AverageGrade = enrollments.Any() ? enrollments.Average(e => e.Grade) : 0;

        return View();
    }
}