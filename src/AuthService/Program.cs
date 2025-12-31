using AuthService;
using AuthService.Data;
using Duende.IdentityServer.EntityFramework;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default")
           ?? "Host=postgres;Database=portal;Username=portal;Password=secure123";

// Только ApplicationDbContext регистрируем явно
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseNpgsql(conn, o => o.MigrationsAssembly("AuthService")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews(); // ← ДОБАВЬ ЭТУ СТРОКУ
builder.Services.AddRazorPages();
builder.Services.AddAuthorization();

// IdentityServer — без AddDbContext для ConfigurationDbContext!
builder.Services.AddIdentityServer()
    .AddAspNetIdentity<ApplicationUser>()
    .AddConfigurationStore(options =>
        options.ConfigureDbContext = b => b.UseNpgsql(conn, o => o.MigrationsAssembly("AuthService")))
    .AddOperationalStore(options =>
        options.ConfigureDbContext = b => b.UseNpgsql(conn, o => o.MigrationsAssembly("AuthService")))
    .AddDeveloperSigningCredential();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var appCtx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    appCtx.Database.Migrate();

    var confCtx = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
    var opCtx = scope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>();
    
    confCtx.Database.Migrate();
    opCtx.Database.Migrate();

    if (!confCtx.Clients.Any())
        SeedConfig.EnsureSeedData(confCtx);
}

app.UseCors("AllowFrontend");
app.UseStaticFiles();
app.UseRouting();
app.UseIdentityServer();
app.UseAuthorization();


app.MapGet("/", () => "Auth Service ready. Go to /account/login");
app.MapRazorPages();

app.Run();