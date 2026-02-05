using FootballAI.Business.Abstract;
using FootballAI.Business.AIService;
using FootballAI.Business.ApiService.ApiAbstract;
using FootballAI.Business.ApiService.ApiConcrete;
using FootballAI.Business.Concrete;
using FootballAI.DataAccess.Abstract;
using FootballAI.DataAccess.Concrete;
using FootballAI.DataAccess.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- MERKEZI GENERIC KAYITLAR ---
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IGenericService<>), typeof(GenericManager<>));

// 1. Servisleri Ekle
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ITeamRepository, EfTeamRepository>();
builder.Services.AddScoped<ITeamService, TeamManager>();

builder.Services.AddScoped<IPlayerRepository, EfPlayerRepository>();
builder.Services.AddScoped<IPlayerService, PlayerManager>();

builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IUserService, UserManager>();

// Groq AI Service - HttpClient ile birlikte kayýt
builder.Services.AddHttpClient<IGroqAIService, GroqAIService>();

// Football API Servis Kaydý - BURAYI GÜNCELLEDÝK
builder.Services.AddHttpClient<IFootballApiService, FootballApiManager>(client =>
{
    var apiUrl = builder.Configuration["ApiFootball:ApiUrl"];

    if (string.IsNullOrEmpty(apiUrl))
    {
        throw new Exception("HATA: appsettings.json içerisinde ApiFootball:ApiUrl tanýmlý deðil!");
    }

    // URL'nin sonuna slash ekleyerek Manager içindeki endpoint birleþimlerini garantiye alýyoruz
    client.BaseAddress = new Uri(apiUrl.EndsWith("/") ? apiUrl : apiUrl + "/");
});

//Login Ýþlemleri
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Giriþ yapmamýþ kullanýcýyý buraya yönlendir!
        options.LogoutPath = "/Login/Logout"; // Çýkýþ yapýnca buraya gitsin
        options.AccessDeniedPath = "/Login/AccessDenied"; // Yetkisi yetmeyene "Yasak" de
        options.Cookie.Name = "FootballAI.Auth"; // Tarayýcýdaki biletin adý
    });

builder.Services.AddAuthorization(options =>  //Kullanýcý Rolleri!
{
    // Sadece Adminlerin girebileceði yerler için
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

    // Hem Admin hem Scoutlarýn girebileceði yerler için
    options.AddPolicy("ScoutOrAdmin", policy => policy.RequireRole("Admin", "Scout"));
});

// DbContext kaydý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Uygulamayý Ýnþa Et
var app = builder.Build();

// 3. Middleware/Pipeline Ayarlarý
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); // Önce rotayý belirle

app.UseAuthentication(); // Kimsin? (Bilet kontrolü)
app.UseAuthorization();  // Nereye girebilirsin? (Yetki kontrolü)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();