using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using laundry.Models; // Pastikan ini sesuai namespace model database Anda
using Microsoft.EntityFrameworkCore;

namespace laundry.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly LaundrypboContext _context;

        public AuthController(LaundrypboContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
        {
            // 1. Cek User di Database
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                // Login Gagal: Balik ke halaman login dengan pesan error
                return Redirect("/login?error=Username atau password salah!");
            }

            // 2. Buat Data Session (Claims)
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role), // Simpan role di cookie
        new Claim("UserId", user.IdUser.ToString())
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
            };

            // 3. PENTING: Buat Cookie (Surat Izin)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // 4. LOGIKA REDIRECT (Pindahkan dari Razor ke sini)
            if (user.Role.ToLower() == "admin")
            {
                return Redirect("/admin/dashboard");
            }
            else
            {
                return Redirect("/transaksi");
            }
        }

        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/Login");
        }
    }
}