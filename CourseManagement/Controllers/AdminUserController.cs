using CourseManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CourseManagement.ViewModels;

[Authorize(Roles = "Admin")]
public class AdminUserController : Controller
{
    private readonly AppDbContext _context;
    public AdminUserController(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.ToListAsync();
        return View(users);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult ChangeRole(string? email)
    {
        var model = new ChangeRoleViewModel
        {
            Email = email ?? string.Empty
        };

        return View(model);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> ChangeRole(ChangeRoleViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == model.Email);

        if (user == null)
        {
            ModelState.AddModelError("Email", "No user found with this email");
            return View(model);
        }

        var currentAdminEmail = User.FindFirstValue(ClaimTypes.Email);

        if (user.Email == currentAdminEmail)
        {
            ModelState.AddModelError(string.Empty, "You cannot change your own role");
            return View(model);
        }

        user.Role = model.Role;
        await _context.SaveChangesAsync();

        TempData["Message"] = "User role updated successfully";
        return RedirectToAction(nameof(Index));
    }



}
