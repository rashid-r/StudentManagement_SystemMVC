using Microsoft.AspNetCore.Mvc;
using StudentManagement_SystemMVC.Models;
using StudentManagement_SystemMVC.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement_SystemMVC.Controllers;

public class StudentController : Controller
{
    private readonly IGenericRepository<Student> _studentRepo;

    public StudentController(IGenericRepository<Student> studentRepo)
    {
        _studentRepo = studentRepo;
    }

    private string GetRole() => HttpContext.Session.GetString("UserRole") ?? "";

    public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 10)
    {
        if (GetRole() != "Admin") return Unauthorized();

        var students = await _studentRepo.GetAllAsync();
        if (!string.IsNullOrEmpty(search))
        {
            students = students.Where(s => s.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        var count = students.Count();
        var items = students.Skip((page - 1) * pageSize).Take(pageSize);
        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        ViewBag.Search = search;
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (GetRole() != "Admin") return Unauthorized();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Student student)
    {
        if (GetRole() != "Admin") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _studentRepo.AddAsync(student);
            return RedirectToAction(nameof(Index));
        }
        return View(student);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (GetRole() != "Admin") return Unauthorized();
        var student = await _studentRepo.GetByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Student student)
    {
        if (GetRole() != "Admin") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _studentRepo.UpdateAsync(student);
            return RedirectToAction(nameof(Index));
        }
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (GetRole() != "Admin") return Unauthorized();
        await _studentRepo.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        if (GetRole() != "Student") return Unauthorized();
        var email = HttpContext.Session.GetString("Email");
        var student = (await _studentRepo.GetAllAsync()).FirstOrDefault(s => s.Email == email);
        if (student == null) return NotFound();
        return View(student);
    }
}