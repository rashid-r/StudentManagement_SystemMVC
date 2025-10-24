using Microsoft.AspNetCore.Mvc;
using StudentManagement_SystemMVC.Models;
using StudentManagement_SystemMVC.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement_SystemMVC.Controllers;

public class CourseController : Controller
{
    private readonly IGenericRepository<Course> _courseRepo;

    public CourseController(IGenericRepository<Course> courseRepo)
    {
        _courseRepo = courseRepo;
    }

    private string GetRole() => HttpContext.Session.GetString("UserRole") ?? "";

    public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 10)
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();

        var courses = await _courseRepo.GetAllAsync();
        if (!string.IsNullOrEmpty(search))
        {
            courses = courses.Where(c => c.CourseName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        var count = courses.Count();
        var items = courses.Skip((page - 1) * pageSize).Take(pageSize);
        ViewBag.Page = page;
        ViewBag.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        ViewBag.Search = search;
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Course course)
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _courseRepo.AddAsync(course);
            return RedirectToAction(nameof(Index));
        }
        return View(course);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();
        var course = await _courseRepo.GetByIdAsync(id);
        if (course == null) return NotFound();
        return View(course);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Course course)
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();
        if (ModelState.IsValid)
        {
            await _courseRepo.UpdateAsync(course);
            return RedirectToAction(nameof(Index));
        }
        return View(course);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (GetRole() != "Admin" && GetRole() != "Teacher") return Unauthorized();
        await _courseRepo.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}