using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Domain.Enums;

namespace OnlineExamination.Infrastructure.Identity;

/// <summary>
/// Seeds initial roles and a default admin user into the database.
/// WHY: On first run, the app needs Admin/Teacher/Student roles to exist.
/// Without seeding, no one can register because there are no roles to assign.
/// Also creates a default admin account so you can log in immediately.
/// </summary>
public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // --- Seed Roles ---
        string[] roles = { "Admin", "Teacher", "Student" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // --- Seed Default Admin User ---
        var adminEmail = "satyamjha205@gmail.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                FullName = "Satyam Jha",
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true, 
                Address = "Indore, madhyapradesh 453332",
                Status = TeacherStatus.Approved,
                IsApproved = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
