using StudentManagement_SystemMVC.Models;

namespace StudentManagement_SystemMVC.Services;

public interface IAccountService
{
    Task<ApplicationUser?> LoginAsync(string email, string password);
    Task RegisterAsync(ApplicationUser user, string password);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}