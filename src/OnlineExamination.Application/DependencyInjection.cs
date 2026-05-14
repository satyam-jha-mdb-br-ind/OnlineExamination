using Microsoft.Extensions.DependencyInjection;
using OnlineExamination.Application.Interfaces;
using OnlineExamination.Application.Services;

namespace OnlineExamination.Application;

/// <summary>
/// Registers all Application layer services into the DI container.
/// WHY: Each layer is responsible for registering its own services.
/// Program.cs just calls AddApplicationServices() — clean and modular.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register business logic services
        services.AddScoped<IExamService, ExamService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IExamAttemptService, ExamAttemptService>();
        services.AddScoped<ITeacherService, TeacherService>();

        return services;
    }
}
