using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineExamination.Application.DTOs.Auth;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Handles user authentication: Register, Login, Logout.
/// WHY: Authentication is separate from other controllers because it has unique concerns
/// (Identity, cookies, redirects). Keeping it isolated makes it easy to maintain.
/// </summary>
public class AuthController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    // GET: /Auth/Register
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View();
    }

    // POST: /Auth/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Only allow Student and Teacher roles for self-registration
        // Admin is seeded, not self-registered
        if (model.Role != "Student" && model.Role != "Teacher")
        {
            ModelState.AddModelError("Role", "Invalid role selected.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            UserName = model.Email,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            Address = model.Address,
            DateOfBirth = model.DateOfBirth,
            StudentId = model.StudentId,
            // Teachers start as Pending, Students are approved by default
            IsApproved = model.Role == "Student",
            Status = model.Role == "Student" ? TeacherStatus.Approved : TeacherStatus.PendingApproval
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            // Assign the selected role
            await _userManager.AddToRoleAsync(user, model.Role);

            // Auto-login after registration
            await _signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction("Index", "Dashboard");
        }

        // Show Identity errors (e.g., "Password too weak", "Email already taken")
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    // GET: /Auth/Login
    public IActionResult Login(string? returnUrl = null, string? error = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        if (error == "AccountStatusChanged")
        {
            ViewBag.ErrorMessage = "Your account status has been updated by an administrator. Please log in again.";
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Auth/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            
            // Check Teacher Approval Status
            if (user != null && await _userManager.IsInRoleAsync(user, "Teacher"))
            {
                if (!user.IsApproved)
                {
                    await _signInManager.SignOutAsync();
                    
                    string message = user.Status switch
                    {
                        TeacherStatus.PendingApproval => "Your teacher account is pending admin approval.",
                        TeacherStatus.Rejected => "Your teacher application has been rejected.",
                        TeacherStatus.Suspended => "Your teacher account is temporarily suspended.",
                        TeacherStatus.Blocked => "Your account has been blocked. Please contact support.",
                        _ => "Your account is not approved yet."
                    };
                    
                    ModelState.AddModelError(string.Empty, message);
                    return View(model);
                }
            }

            return LocalRedirect(returnUrl ?? Url.Action("Index", "Dashboard")!);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Account locked out. Please try again later.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    // POST: /Auth/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET: /Auth/AccessDenied
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
