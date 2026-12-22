using ExamPortal.Data;
using ExamPortal.Hubs;
using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Optional local file ExamPortal/.env (KEY=VALUE per line, not stored in Git): AdminPassword, TeacherPassword, StudentPassword
var envFile = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (File.Exists(envFile))
{
    var values = File.ReadAllLines(envFile)
        .Where(line => line.Contains('=') && !line.TrimStart().StartsWith("#"))
        .ToDictionary(line => line.Split('=')[0].Trim(), line => line.Substring(line.IndexOf('=') + 1).Trim());
    builder.Configuration.AddInMemoryCollection(values);
}

// Add MVC. AutoValidateAntiforgeryToken adds CSRF protection to every POST form.
// UI texts (labels, validation and messages) are read from Resources/SharedResource.resx
builder.Services.AddLocalization();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
})
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(ExamPortal.SharedResource)));

// AJAX requests send the CSRF token in this header
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Database connection: the connection string is read from appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity: membership, password hashing and roles (Admin, Teacher, Student)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Simple rule: at least 6 characters is enough
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddClaimsPrincipalFactory<ExamPortal.Data.AppClaimsPrincipalFactory>();

// Anonymous users are redirected here
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
});

// Dependency Injection: repository classes
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<ExamRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<AttemptRepository>();

builder.Services.AddSignalR();

// AutoMapper: Model <-> ViewModel conversions (Mapping/MappingProfile.cs)
builder.Services.AddAutoMapper(typeof(ExamPortal.Mapping.MappingProfile));

// A deactivated user's cookie becomes invalid on the next request
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

var app = builder.Build();

// On startup: apply pending migrations and add the seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    services.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    SeedData.Run(services.GetRequiredService<ApplicationDbContext>(),
        services.GetRequiredService<UserManager<ApplicationUser>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>(),
        builder.Configuration["AdminPassword"],
        builder.Configuration["TeacherPassword"],
        builder.Configuration["StudentPassword"]);
}

app.UseStaticFiles();
app.UseRouting();

// Order matters: authentication (who are you?) first, then authorization (are you allowed?)
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ResultHub>("/resultHub");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
