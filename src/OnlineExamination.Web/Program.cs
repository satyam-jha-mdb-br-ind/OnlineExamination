using OnlineExamination.Application;
using OnlineExamination.Infrastructure;
using OnlineExamination.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// --- Register services from each layer ---
// WHY: Each layer has its own DependencyInjection.cs that registers its services.
// This keeps Program.cs clean — it just calls the extension methods.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add MVC services
builder.Services.AddControllersWithViews();

// Required for ICurrentUserService to access HttpContext
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// --- Seed roles and admin user on startup ---
// WHY: On first run (or after DB reset), we need roles and an admin user to exist.
using (var scope = app.Services.CreateScope())
{
    await SeedData.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// IMPORTANT ORDER: Authentication BEFORE Authorization
// WHY: The app needs to know WHO you are before checking WHAT you can access.
app.UseAuthentication();

// Real-time teacher approval check
app.UseMiddleware<OnlineExamination.Web.Middleware.TeacherApprovalMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
