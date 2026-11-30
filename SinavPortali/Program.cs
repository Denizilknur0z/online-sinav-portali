using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPortali.Data;
using SinavPortali.Repositories;

var builder = WebApplication.CreateBuilder(args);

// MVC'yi ekle. AutoValidateAntiforgeryToken: tüm POST formlarında CSRF koruması sağlar.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// AJAX isteklerinde CSRF anahtarını bu başlık adıyla göndereceğiz
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Veritabanı bağlantısı: connection string appsettings.json dosyasından okunur
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VarsayilanBaglanti")));

// Dependency Injection: Interface istenince hangi sınıfın verileceğini söylüyoruz
builder.Services.AddScoped<ISinavRepository, SinavRepository>();
builder.Services.AddScoped<ISoruRepository, SoruRepository>();
builder.Services.AddScoped<IYoneticiRepository, YoneticiRepository>();

// Cookie Authentication: giriş yapan kullanıcı tarayıcıda bir cookie ile hatırlanır
builder.Services.AddAuthentication("YoneticiCerez")
    .AddCookie("YoneticiCerez", options =>
    {
        options.LoginPath = "/Hesap/Giris";        // Giriş yapmamışsa buraya yönlendirilir
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

var app = builder.Build();

// Uygulama açılırken: bekleyen Migration'ları uygula ve başlangıç verilerini (Seed) ekle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UygulamaDbContext>();
    db.Database.Migrate();

    // Başlangıç verilerini ekle (veri zaten varsa tekrar eklemez)
    VeriEkleyici.Calistir(db, builder.Configuration["YoneticiSifresi"]);
}

app.UseStaticFiles();
app.UseRouting();

// Sıra önemli: önce kimlik doğrulama (kimsin?), sonra yetkilendirme (girebilir misin?)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Panel}/{action=Index}/{id?}");

app.Run();
