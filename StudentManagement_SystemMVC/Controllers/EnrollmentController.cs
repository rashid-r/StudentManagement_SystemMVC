using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagement_SystemMVC.Models;
using StudentManagement_SystemMVC.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement_SystemMVC.Controllers;

public class EnrollmentController : Controller
{
    private readonly IGenericRepository<Enrollment> _enrollmentRepo;
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly IGenericRepository<Course> _courseRepo;

    public EnrollmentController(IGenericRepository<Enrollment> enrollmentRepo, IGenericRepository<Student> studentRepo, IGenericRepository<Course> courseRepo)
    {
        _enrollmentRepo = enrollmentRepo;
        _studentRepo = studentRepo;
        _courseRepo = courseRepo;
    }

    private string GetRole() => HttpContext.Session.GetString("UserRole") ?? "";

    public async Task<IActionResult> Index()
    {
        if (GetRole() != "Admin") return Unauthorized();
        var enrollments = await _enrollmentRepo.GetAllAsync();
        return View(enrollments);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (GetRole() != "Admin") return Unauthorized();
        ViewBag.Students = new SelectList(await _studentRepo.GetAllAsync(), "StudentId", "Name");
        ViewBag.Courses = new SelectList(await _courseRepo.GetAllAsync(), "CourseId", "CourseName");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Enrollment enrollment)
    {
        if (GetRole() != "Admin") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _enrollmentRepo.AddAsync(enrollment);
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Students = new SelectList(await _studentRepo.GetAllAsync(), "StudentId", "Name");
        ViewBag.Courses = new SelectList(await _courseRepo.GetAllAsync(), "CourseId", "CourseName");
        return View(enrollment);
    }

    public async Task<IActionResult> AssignGrades()
    {
        if (GetRole() != "Teacher") return Unauthorized();
        var enrollments = await _enrollmentRepo.GetAllAsync();
        return View(enrollments);
    }

    [HttpGet]
    public async Task<IActionResult> EditGrade(int id)
    {
        if (GetRole() != "Teacher") return Unauthorized();
        var enrollment = await _enrollmentRepo.GetByIdAsync(id);
        if (enrollment == null) return NotFound();
        return View(enrollment);
    }

    [HttpPost]
    public async Task<IActionResult> EditGrade(Enrollment enrollment)
    {
        if (GetRole() != "Teacher") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _enrollmentRepo.UpdateAsync(enrollment);
            return RedirectToAction("AssignGrades");
        }
        return View(enrollment);
    }

    public async Task<IActionResult> MyEnrollments()
    {
        if (GetRole() != "Student") return Unauthorized();
        var email = HttpContext.Session.GetString("Email");
        var student = (await _studentRepo.GetAllAsync()).FirstOrDefault(s => s.Email == email);
        if (student == null) return NotFound();
        var enrollments = (await _enrollmentRepo.GetAllAsync()).Where(e => e.StudentId == student.StudentId);
        return View(enrollments);
    }
}