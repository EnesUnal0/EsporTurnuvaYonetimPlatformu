using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Espor_Turnuva_Yönetim_Platformu.Data;
using Espor_Turnuva_Yönetim_Platformu.Data.Seed;
using Espor_Turnuva_Yönetim_Platformu.Models;
using Espor_Turnuva_Yönetim_Platformu.Repositories.Implementations;
using Espor_Turnuva_Yönetim_Platformu.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// MVC servisleri
builder.Services.AddControllersWithViews();


// ========================================
// 1. VERİTABANI BAĞLANTISI
// ========================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection bulunamadı.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


// ========================================
// 2. ASP.NET CORE IDENTITY
// ========================================

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Kullanıcı ayarları
    options.User.RequireUniqueEmail = true;

    // E-posta doğrulaması şimdilik zorunlu değil
    options.SignIn.RequireConfirmedAccount = false;

    // Şifre güvenliği
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Hesap kilitleme
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(10);

})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddErrorDescriber<TurkishIdentityErrorDescriber>()
.AddDefaultTokenProviders();


// ========================================
// 3. LOGIN VE ACCESS DENIED AYARLARI
// ========================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


// ========================================
// 3.1 DEPENDENCY INJECTION (REPOSITORY VE SERVICE)
// ========================================

// Scoped: her HTTP isteği için bir nesne oluşturulur.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<ITournamentService, TournamentService>();
builder.Services.AddScoped<ITournamentEntryService, TournamentEntryService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Dünyadan Maçlar sayfası: dış servise istek atan HttpClient ve bellek önbelleği
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IWorldMatchService, WorldMatchService>(client =>
{
    client.BaseAddress = new Uri("https://api.pandascore.co/");
    client.Timeout = TimeSpan.FromSeconds(10);
});


// ========================================
// 4. UYGULAMAYI OLUŞTUR
// ========================================

var app = builder.Build();


// ========================================
// 5. ADMIN VE USER ROLLERİNİ OLUŞTUR
// ========================================

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);

    // Demo:Password ayarı girilmemişse hiçbir şey yapmaz
    await DemoDataSeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);
}


// ========================================
// 6. HTTP AYARLARI
// ========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// MapStaticAssets yalnızca derleme sırasında var olan dosyaları sunar.
// Sonradan yüklenen görseller (wwwroot/uploads) için bu satır gerekir.
app.UseStaticFiles();

app.UseRouting();


// ========================================
// 7. KİMLİK DOĞRULAMA VE YETKİLENDİRME
// ========================================

app.UseAuthentication();

app.UseAuthorization();


// ========================================
// 8. STATİK DOSYALAR
// ========================================

app.MapStaticAssets();


// ========================================
// 9. ADMIN AREA ROUTE
// ========================================

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


// ========================================
// 10. NORMAL MVC ROUTE
// ========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();