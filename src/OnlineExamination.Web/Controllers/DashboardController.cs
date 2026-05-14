using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OnlineExamination.Web.Controllers;

/// <summary>
/// Role-based dashboard routing.
/// WHY: After login, each role sees a different dashboard.
/// This controller checks the user's role and shows the appropriate view.
/// </summary>
[Authorize] // Must be logged in to access any dashboard
public class DashboardController : Controller
{
    // GET: /Dashboard
    [HttpGet]
    public IActionResult Index()
    {
        // Redirect to role-specific dashboard
        if (User.IsInRole("Admin"))
            return View("Admin");
        else if (User.IsInRole("Teacher"))
            return View("Teacher");
        else if (User.IsInRole("Student"))
            return View("Student");

        return RedirectToAction("Login", "Auth");
    }
}
