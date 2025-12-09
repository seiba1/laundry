using laundry.Components;
using Microsoft.EntityFrameworkCore;
using laundry.Models;
using laundry.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "server=localhost;database=laundrypbo;user=root;password=";

builder.Services.AddDbContext<LaundrypboContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 1. Konfigurasi Service Autentikasi (Ini sudah benar)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/login";
    // TAMBAHKAN BARIS INI:
    options.AccessDeniedPath = "/login"; // Jika ditolak, kembalikan ke login
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
});

// 2. Service Blazor Auth (Ini juga sudah benar untuk .NET 8)
builder.Services.AddAuthenticationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ProtectedSessionStorage>();
//builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ... kode builder di atas biarkan ...
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// --- TAMBAHKAN/PASTIKAN BAGIAN INI ADA & URUTANNYA BENAR ---
app.UseRouting();

app.UseAuthentication(); // <--- WAJIB: Atasi Error InvalidOperationException
app.UseAuthorization();  // <--- WAJIB

app.UseAntiforgery();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();