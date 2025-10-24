using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_SystemMVC.Models;
using StudentManagement_SystemMVC.Repositories;
using StudentManagement_SystemMVC.Services;
using System.Threading.Tasks;

namespace StudentManagement_SystemMVC.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly ApplicationDbContext _context;

    public AccountController(IAccountService accountService, IGenericRepository<Student> studentRepo, ApplicationDbContext context)
    {
        _accountService = accountService;
        _studentRepo = studentRepo;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _accountService.LoginAsync(model.Email, model.Password);
            if (user != null)
            {
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetInt32("UserId", user.UserId);
                switch (user.Role)
                {
                    case "Admin":
                        return RedirectToAction("Dashboard", "Home");
                    case "Teacher":
                        return RedirectToAction("Index", "Course");
                    case "Student":
                        return RedirectToAction("Profile", "Student");
                    default:
                        return RedirectToAction("Index", "Home");
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
            }
            else if (model.Password.Length < 6)
            {
                ModelState.AddModelError("Password", "Password must be at least 6 characters.");
            }
            else
            {
                var user = new ApplicationUser { Username = model.Username, Email = model.Email, Role = model.Role };
                await _accountService.RegisterAsync(user, model.Password);
                if (model.Role == "Student")
                {
                    var student = new Student { Name = model.Username, Email = model.Email, DOB = DateTime.Now };
                    await _studentRepo.AddAsync(student);
                }
                return RedirectToAction("Login");
            }
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}