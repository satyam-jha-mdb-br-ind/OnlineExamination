using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using OnlineExamination.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Domain.Entities;
using OnlineExamination.Infrastructure.Data;
using OnlineExamination.Infrastructure.Repositories;
using OnlineExamination.Infrastructure.Services;

namespace OnlineExamination.Infrastructure;

/// <summary>
/// Registers all Infrastructure services into the DI container.
/// WHY: Each layer registers its own services. Program.cs calls AddInfrastructureServices()
/// which sets up the database, Identity, and all repository implementations.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // --- Database (EF Core + SQL Server) ---
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Register DbContext as the Application layer interface
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // --- ASP.NET Core Identity ---
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password settings (relaxed for development, tighten for production)
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;

            // User settings
            options.User.RequireUniqueEmail = true;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Configure cookie (where to redirect for login/access denied)
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Auth/Login";
            options.LogoutPath = "/Auth/Logout";
            options.AccessDeniedPath = "/Auth/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(24);
        });

        // --- Authorization Policies ---
        // WHY: Centralized policy management makes it easy to change rules across the app.
        services.AddAuthorization(options =>
        {
            options.AddPolicy("ApprovedTeacher", policy => 
                policy.Requirements.Add(new ApprovedTeacherRequirement()));
        });

        // Register requirement handler
        services.AddScoped<IAuthorizationHandler, ApprovedTeacherHandler>();

        // --- Repositories ---
        services.AddScoped<IExamRepository, ExamRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IExamAttemptRepository, ExamAttemptRepository>();

        // --- Services ---
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
