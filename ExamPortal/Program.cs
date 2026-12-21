using ExamPortal.Data;
using ExamPortal.Hubs;
using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC'yi ekle. AutoValidateAntiforgeryToken: tüm POST formlarında CSRF koruması sağlar.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// AJAX isteklerinde CSRF anahtarını bu başlık adıyla göndereceğiz
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Veritabanı bağlantısı: connection string appsettings.json dosyasından okunur
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity: üyelik, şifre hash'leme ve roller (Admin, Student)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Basit kural: en az 6 karakter yeterli
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Giriş yapmamış kullanıcı buraya yönlendirilir
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
});

// Dependency Injection: Repository sınıfları
builder.Services.AddScoped<ExamRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<AttemptRepository>();

builder.Services.AddSignalR();

var app = builder.Build();

// Uygulama açılırken: bekleyen Migration'ları uygula ve başlangıç verilerini (Seed) ekle
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    services.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    SeedData.Run(services.GetRequiredService<ApplicationDbContext>(),
        services.GetRequiredService<UserManager<ApplicationUser>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>(),
        builder.Configuration["AdminPassword"],
        builder.Configuration["StudentPassword"]);
}

app.UseStaticFiles();
app.UseRouting();

// Sıra önemli: önce kimlik doğrulama (kimsin?), sonra yetkilendirme (girebilir misin?)
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ResultHub>("/resultHub");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
